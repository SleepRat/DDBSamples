using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFOV : MonoBehaviour
{
    [Header("References")]
    [SerializeField] PlayerEntity Brain;
    [SerializeField] PlayerMovement movement;
    [SerializeField] Color fogColor;
    public LightSource playerLight;
    public float renderDistance;
    [Header("Debug")]
    [SerializeField] float minimumIntensity = .15f;
    [Header("Debug")]
    [SerializeField] bool enableDebug;
    [SerializeField] GameObject lightTile;
    [SerializeField] Transform lightGroup;

    bool hasBlind = false;
    public bool isBlind = false;
    int baseFog;
    int blindFog;

    public static PlayerFOV Instance;
    FloorGenerator generator;
    Vector2 start;

    [SerializeField] public HashSet<Vector2> calculated = new HashSet<Vector2>();
    [SerializeField] public HashSet<Vector2> calculatedStatic = new HashSet<Vector2>();
    [SerializeField] public List<NPCEntity> visibleEntities = new List<NPCEntity>();
    [SerializeField] public List<NPCEntity> visibleEnemies = new List<NPCEntity>();
    public List<LightSource> lights = new List<LightSource>();

    private void Awake() => Instance = this;
    private void Start()
    {
        baseFog = SortingLayer.NameToID("FOG");
        blindFog = SortingLayer.NameToID("BlindFOG");
        generator = FloorGenerator.Instance;
        ResetLights();
        ProcessTurn();
    }
    
    public void ProcessTurn()
    {
        if (generator == null) { generator = FloorGenerator.Instance; }
        hasBlind = Brain.Stats.HasEffect(StatusEffect.Blind);
        RefreshLightMap();
        CalculateLighting();
        if (isBlind && !hasBlind)
        {
            foreach (FogTile tile in generator.FogTiles.Values) tile.sr.sortingLayerID = baseFog;
            isBlind = false;
        }

    }
    void RefreshLightMap()
    {
        foreach (FogTile tile in generator.FogTiles.Values)
        {
            tile.lightAmount = 0;
            tile.Visible = false;
            tile.lightColor = Color.white;
            if (hasBlind && !isBlind)
            {
                tile.Blind();
                tile.sr.sortingLayerID = blindFog;
            }
            else if (!hasBlind) tile.UpdateLight(0);
        }
        if (hasBlind && !isBlind) isBlind = true;
        if (enableDebug)
        {
            foreach (Transform child in lightGroup)
                Destroy(child.gameObject);
        }

        GameManager.VisibleTiles.Clear();
    }
    void CalculateLighting()
    {
        calculated.Clear();
        calculatedStatic.Clear();
        if (hasBlind) return;
        start = Brain.position;
        calculated.Add(start);
        float distance = 0;
        float falloff = Mathf.Clamp(1 - distance / playerLight.intensity, minimumIntensity, 1);
        if (isBlind) generator.FogTiles[start].Unblind(falloff);
        else generator.ApplyLight(start, falloff, fogColor);
        GameManager.VisibleTiles.Add(start);
        if (enableDebug)
            Instantiate(lightTile, start, Quaternion.identity, lightGroup);
        for (int i = visibleEntities.Count - 1; i >= 0; i--)
            if (visibleEntities[i].CreatureType != CreatureType.Ally) UnregisterVisibility(visibleEntities[i]);

        foreach (LightSource light in lights)
            PerformStatic(light);
        Perform(playerLight);
        if(visibleEntities.Count > 0)
        {
            int visible = 0;
            foreach(NPCEntity entity in visibleEntities)
            {
                if (entity.CreatureType == CreatureType.Enemy)
                {
                    visible++;
                    visibleEnemies.Add(entity);
                }
            }
            Brain.enemySpotted = visible > 0;
        }
        else Brain.enemySpotted = false;
    }
    public void ResetLights() { lights.Clear(); }
    void Perform(LightSource light)
    {
        for (var q = 0; q < 4; q++)
        {
            Quadrant quadrant = new Quadrant((Cardinal)q, start);
            void Scan(Row row)
            {
                
                if (row.depth > light.radius) { return; }
                Vector2 prevTile = Vector2.zero;
                foreach (Vector2 point in row.Tiles())
                {
                    if (IsWall(point) || IsSymmetric(row, point))
                        Reveal(point);
                    if (prevTile != Vector2.zero)
                    {
                        if (IsWall(prevTile) && IsFloor(point))
                            row.startSlope = Slope(point);
                        if (IsFloor(prevTile) && IsWall(point))
                        {
                            Row nextRow = row.Next();
                            nextRow.endSlope = Slope(point);
                            Scan(nextRow);
                        }
                    }
                    prevTile = point;
                }
                if (prevTile != Vector2.zero)
                {
                    if (IsFloor(prevTile))
                        Scan(row.Next());
                }
                return;
            }

            bool IsWall(Vector2 point)
            {
                TTile tile = generator.AllTiles[quadrant.Transform(point)];
                if (tile == null) return false;
                else
                    return tile is WallTile;
            }

            bool IsFloor(Vector2 point)
            {
                TTile tile = generator.AllTiles[quadrant.Transform(point)];
                if (tile == null) return false;
                else
                    return tile is FloorTile;
            }
            void Reveal(Vector2 tile)
            {
                Vector2 point = quadrant.Transform(tile);
                int manhattan = Mathf.Abs((int)point.x - (int)start.x) + Mathf.Abs((int)point.y - (int)start.y); //(2 - 0) + (2 - 0) = 4
                if (manhattan > light.radius)
                    return;
                if (!calculated.Contains(point))
                {
                    calculated.Add(point);
                    CheckForEntity(point);

                    float distance = Vector2.Distance(start, point);
                    float falloff = Mathf.Clamp( 1f - (float)distance / light.radius, minimumIntensity, 1f );
                    if (isBlind) generator.FogTiles[point].Unblind(falloff);
                    else generator.ApplyLight(point, falloff, playerLight.color);
                    GameManager.VisibleTiles.Add(point);
                    if (enableDebug)
                        Instantiate(lightTile, point, Quaternion.identity, lightGroup);
                }
            }
            void CheckForEntity(Vector2 point)
            {
                LayerMask mask = LayerMask.GetMask("Entity");
                Collider2D hit = Physics2D.OverlapBox(point, new Vector2(.8f, .8f), 0, mask);
                if (hit != null && hit.TryGetComponent<NPCEntity>(out NPCEntity npc))
                    RegisterVisibility(npc);
            }

            float Slope(Vector2 tile)
            {
                int row = (int)tile.x;
                int col = (int)tile.y;
                return ((col - .5f) / row);
            }

            bool IsSymmetric(Row row, Vector2 tile)
            {
                int rowDepth = (int)tile.x;
                int col = (int)tile.y;
                return (col >= rowDepth * row.startSlope && col <= row.depth * row.endSlope);
            }

            Row firstRow = new Row(1, -1, 1);
            Scan(firstRow);
        }
    }
    void PerformStatic(LightSource light)
    {
        Vector2 origin = light.transform.position;
        calculatedStatic.Clear();
        calculatedStatic.Add(origin);
        float distance = Vector2.Distance(origin, origin);
        float falloff = Mathf.Clamp(1 - distance / light.intensity, minimumIntensity, 1);
        if (isBlind) generator.FogTiles[origin].Unblind(falloff);
        else generator.ApplyLight(origin, falloff, light.color);
        GameManager.VisibleTiles.Add(origin);
        if (enableDebug)
            Instantiate(lightTile, origin, Quaternion.identity, lightGroup);
        for (var q = 0; q < 4; q++)
        {
            Quadrant quadrant = new Quadrant((Cardinal)q, origin);
            void Scan(Row row)
            {
                if (row.depth > light.radius) { return; }
                Vector2 prevTile = Vector2.zero;
                foreach (Vector2 point in row.Tiles())
                {
                    if (IsWall(point) || IsSymmetric(row, point))
                        Reveal(point);
                    if (prevTile != Vector2.zero)
                    {
                        if (IsWall(prevTile) && IsFloor(point))
                            row.startSlope = Slope(point);
                        if (IsFloor(prevTile) && IsWall(point))
                        {
                            Row nextRow = row.Next();
                            nextRow.endSlope = Slope(point);
                            Scan(nextRow);
                        }
                    }
                    prevTile = point;
                }
                if (prevTile != Vector2.zero)
                {
                    if (IsFloor(prevTile))
                        Scan(row.Next());
                }
                return;
            }

            bool IsWall(Vector2 point)
            {
                TTile tile = generator.AllTiles[quadrant.Transform(point)];
                if (tile == null) return false;
                else
                    return tile is WallTile;
            }

            bool IsFloor(Vector2 point)
            {
                TTile tile = generator.AllTiles[quadrant.Transform(point)];
                if (tile == null) return false;
                else
                    return tile is FloorTile;
            }
            void Reveal(Vector2 tile)
            {
                Vector2 point = quadrant.Transform(tile);
                if (!calculatedStatic.Contains(point))
                {
                    calculatedStatic.Add(point);
                    CheckForEntity(point);
                    float distance = Vector2.Distance(origin, point);
                    float falloff = Mathf.Clamp(1 - distance / light.intensity, minimumIntensity, 1);
                    if (isBlind) generator.FogTiles[point].Unblind(falloff);
                    else generator.ApplyLight(point, falloff, light.color);
                    if (!GameManager.VisibleTiles.Contains(point))
                        GameManager.VisibleTiles.Add(point);
                    if (enableDebug)
                        Instantiate(lightTile, point, Quaternion.identity, lightGroup);
                    if (visibleEntities.Count > 0)
                    {
                        int visible = 0;
                        foreach (Entity entity in visibleEntities)
                        {
                            if (entity.CreatureType == CreatureType.Enemy) visible++;
                        }
                        Brain.enemySpotted = visible > 0;
                    }
                    else Brain.enemySpotted = false;
                }
            }
            void CheckForEntity(Vector2 point)
            {
                if (CollisionCheck.Entity(point, out Entity npc))
                {
                    if (npc is PlayerEntity) return;
                    if (CameraManager.Instance.InPlayerView(npc.transform.position))
                    {
                        RegisterVisibility((NPCEntity)npc);
                    }
                    else UnregisterVisibility((NPCEntity)npc);
                }
            }
            float Slope(Vector2 tile)
            {
                int row = (int)tile.x;
                int col = (int)tile.y;
                return ((col - .5f) / row);
            }

            bool IsSymmetric(Row row, Vector2 tile)
            {
                int rowDepth = (int)tile.x;
                int col = (int)tile.y;
                return (col >= rowDepth * row.startSlope && col <= row.depth * row.endSlope);
            }

            Row firstRow = new Row(1, -1, 1);
            Scan(firstRow);
        }
    }
    public void RegisterVisibility(NPCEntity entity)
    {
        if (!GameManager.levelReady)
        {
            if (!GameManager.Instance.displayTutTips) return;
        }
        if (!visibleEntities.Contains(entity) && !entity.dead)
            visibleEntities.Add(entity);
        if (!entity.visible)
        {
            entity.visible = true;
            entity.Renderer.UpdateVisibility(true);
        }
        if (Brain.enableGhost) return;
        if (CheckIfSpotted(entity))
        {
            entity.Alert(Brain);
            Brain.ActivateCombatMode();
        }
    }
    public void UnregisterVisibility(NPCEntity entity)
    {
        if (!entity.visible) return;
        if (visibleEntities.Contains(entity)) visibleEntities.Remove(entity);
        if (visibleEnemies.Contains(entity)) visibleEnemies.Remove(entity);
        if (entity.dead) return;
        entity.visible = false;
        entity.Renderer.UpdateVisibility(false);
    }
    public void RemoveEntity(NPCEntity entity)
    {
        if (!entity.visible) return;
        if (visibleEntities.Contains(entity))
        {
            visibleEntities.Remove(entity);
            CheckForEnemies();
        }
    }
    bool CheckIfSpotted(NPCEntity entity) 
    {
        if (entity.CreatureType == CreatureType.Ally) return false;
        return entity.visibleTiles.Contains(start); 
    }
    public void InformEnemies(Vector2 pos)
    {
        foreach(NPCEntity entity in visibleEnemies)
        {
            if (entity.dead) continue;
            if (entity.nearbyEnemies.Contains(Brain) && !entity.visibleTiles.Contains(pos)) entity.Renderer.UpdateColor(Color.magenta);
        }
    }
    void CheckForEnemies()
    {
        bool agro = false;
        foreach (NPCEntity entity in visibleEnemies)
        {
            if (entity.nearbyEnemies.Contains(Brain)) { agro = true; break; }
        }
        if (!agro)
        {
            Brain.enemySpotted = false;
            Brain.DeactivateCombatMode();
        }
    }
}

public enum Cardinal { North, East, South, West }
public class Quadrant
{
    public Cardinal cardinal;
    public Vector2 pos;
    public Quadrant(Cardinal cardinal,Vector2 origin)
    {
        this.cardinal = cardinal;
        this.pos = origin;
    }
    public Vector2 Transform(Vector2 tile)
    {
        int row = (int)tile.x;
        int col = (int)tile.y;
        switch (cardinal)
        {
            // 1, -1,       1,0        1,1
            //Row, Col    Row, Col   Row, Col
            case Cardinal.North:
                return new Vector2(pos.x - col, pos.y + row);
            case Cardinal.East:
                return new Vector2(pos.x + row, pos.y - col);
            case Cardinal.South:
                return new Vector2(pos.x + col, pos.y - row);
            case Cardinal.West:
                return new Vector2(pos.x - row, pos.y - col);
            default: return Vector2.zero;
        }
    }
}
public class Row
{
    public int depth;
    public float startSlope;
    public float endSlope;

    public Row(int depth, float start, float end)
    {
        this.depth = depth;
        this.startSlope = start;
        this.endSlope = end;
    }
    public List<Vector2> Tiles()
    {
        int min = RoundUp(depth * startSlope);
        int max = RoundDown(depth * endSlope);
        List<Vector2> values = new List<Vector2>();
        for (int col = min; col <= max; col++)
        {
            values.Add(new Vector2(depth, col));
        }
        return values;
    }
    public Row Next()
    {
        return new Row(depth + 1, startSlope, endSlope);
    }
    int RoundUp(float x)
    {
        return Mathf.FloorToInt(x + .5f);
    }
    int RoundDown(float x)
    {
        return Mathf.CeilToInt(x - .5f);
    }
}
