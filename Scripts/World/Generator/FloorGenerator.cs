using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FloorGenerator : MonoBehaviour
{
    public static FloorGenerator Instance;
    [Header("References")]
    public DjikstraDebug DDebug;
    public Minimap Minimap;
    [SerializeField] CampSite CampSitePrefab;
    [SerializeField] ParticleSystem Twinkles;
    [SerializeField] ShopKeeper shopKeeperPrefab;
    [SerializeField] AbilityKeeper abilityKeeperPrefab;
    [SerializeField] GameObject ExitPrefab;
    [SerializeField] Transform FogGroup;
    [SerializeField] Transform FloorGroup;
    [SerializeField] Transform WallGroup;
    [SerializeField] Transform ObstacleGroup;
    public Transform ExtraGroup;
    [SerializeField] Transform DecorGroup;
    [SerializeField] Transform DebugGroup;
    [Header("Level")]
    public int currentFloor;
    public int currentArea;
    public int generations;
    [Header("Data")]
    CavernBuilder currentCavernBuilder;
    public CavernDataSO currentCavernData;
    public CustomCavernManager currentCustomCavern;
    KeeperData currentShopKeeperData;
    KeeperData currentAbilityKeeperData;
    [Header("Map")]
    public Vector2 start;
    public Vector2 exit;
    GameObject exitObject;
    Container specialContainer;
    public int padding = 1;

    public Dictionary<Vector2, FloorTile> FloorTiles = new Dictionary<Vector2, FloorTile>();
    public Dictionary<Vector2, FloorTile> FilteredFloors = new Dictionary<Vector2, FloorTile>();
    public Dictionary<Vector2, WallTile> WallTiles = new Dictionary<Vector2, WallTile>();
    public Dictionary<Vector2, FogTile> FogTiles = new Dictionary<Vector2, FogTile>();
    public List<Vector2> ObstacleTiles = new List<Vector2>();
    public Dictionary<Vector2, InteractableDecor> InteractiveTiles = new Dictionary<Vector2, InteractableDecor>();
    public Dictionary<Vector2, LightSource> LightSources = new Dictionary<Vector2, LightSource>();
    public Dictionary<Vector2, TTile> AllTiles = new Dictionary<Vector2, TTile>();

    public List<WallTile> potentialKeeperSpawns = new List<WallTile>();
    public List<Vector2> potentialEnemySpawns = new List<Vector2>();
    public List<Vector2> treasureSpawns = new List<Vector2>();
    public Dictionary<Vector2, SecretCrack> cracks = new Dictionary<Vector2, SecretCrack>();
    public List<Vector2> crackSpawns = new List<Vector2>();
    public List<Vector2> holeSpawns = new List<Vector2>();
    public Dictionary<Vector2, HoleTile> holes = new Dictionary<Vector2, HoleTile>();
    List<Vector2> keeperSpawns = new List<Vector2>();


    private void Awake() { Instance = this; }
    public void ResetBoard()
    {
        currentArea = 1;
        FloorTiles.Clear();
        FilteredFloors.Clear();
        WallTiles.Clear();
        FogTiles.Clear();
        ObstacleTiles.Clear();
        LightSources.Clear();
        InteractiveTiles.Clear();
        AllTiles.Clear();
        potentialEnemySpawns?.Clear();
        treasureSpawns?.Clear();
        holes?.Clear();
        holeSpawns?.Clear();
        cracks?.Clear();
        crackSpawns?.Clear();
        potentialKeeperSpawns?.Clear();
        keeperSpawns?.Clear();
        start = Vector2.zero;
        if (currentCustomCavern != null)
        {
            currentCustomCavern.gameObject.SetActive(false);
            Destroy(currentCustomCavern.gameObject);
        }
        currentCustomCavern = null;
        foreach (Transform group in transform)
        {
            foreach (Transform child in group)
                Destroy(child.gameObject);
        }
        if (Minimap != null) Minimap.ResetGrid();
    }
    public void NewBoard(CavernDataSO newData)
    {
        currentCavernData = newData;
        if (currentCavernData is GenericCavernDataSO generic)
        {
            currentCavernBuilder = new GenericCavern(this, generic);
            BuildFloor();
        }
        else if (currentCavernData is CustomCavernDataSO custom)
        {
            currentCavernBuilder = new CustomCavern(this, custom);
            CustomCavern customFloorBuilder = (CustomCavern)currentCavernBuilder;
            BuildCustomFloor(customFloorBuilder);
        }
        FloorMap.generator = this;
    }
    void BuildFloor()
    {
        GenericCavernDataSO genericData = currentCavernData as GenericCavernDataSO;
        GenericCavern genericCavern = currentCavernBuilder as GenericCavern;
        ResetBoard();
        var emmission = Twinkles.emission;
        emmission.rateOverTime = currentCavernData.TwinkleAmount;
        CreateFloor(currentCavernBuilder.BuildFloor());
        CreateWalls();
        CreateHoles(null);
        CreateFog();
        exitObject = Instantiate(ExitPrefab, exit, Quaternion.identity, ExtraGroup);
        if (genericData.Chests.Length > 0) SpawnTreasure(genericCavern);
        CreateObstacles();
        CreateDecor();
        FilterFloors();
        FloorMap.Initialize(FilteredFloors);
        GetGenericEnemySpawns(genericData);
        if (currentCavernData.SpawnCamp) CreateCamp(genericCavern);
        if (currentCavernData.SpawnKeeper)
        {
            currentShopKeeperData = currentCavernData.ShopKeeperData;
            currentAbilityKeeperData = currentCavernData.AbilityKeeperData;
            SpawnKeepers();
        }
        GetTwinkleSize();
    }
    void BuildCustomFloor(CustomCavern data)
    {
        ResetBoard();
        currentCustomCavern = Instantiate(data.data.Prefab);
        currentCustomCavern.Initialize(data);
        var emmission = Twinkles.emission;
        emmission.rateOverTime = currentCavernData.TwinkleAmount;
        CreateFloor(data.floorTiles);
        WallTile WallPrefab = currentCavernData.WallTile;
        foreach (Vector2 spawn in data.wallTiles)
        {
            WallTile wall = Instantiate(WallPrefab, spawn, Quaternion.identity, WallGroup);
            wall.Initialize(new Coords(spawn));
            WallTiles.Add(spawn, wall);
            potentialKeeperSpawns.Add(wall);
        }
        CreatePadding(WallPrefab);
        CreateHoles(data);
        CreateFog();
        start = data.start;
        exit = data.exit;
        foreach (Vector2 obs in data.obstacleTiles)
        {
            FloorTiles[obs].AddTileEffect(TileEffect.Barrier);
            ObstacleTile instance = Instantiate(currentCavernData.ObstacleTile, obs, Quaternion.identity, ObstacleGroup);
            instance.Initialize(new Coords(obs));
            instance.gameObject.name = $"Obstacle {obs}";
            ObstacleTiles.Add(obs);
        }
        CreateCustomDecor();

        FilterFloors();
        
        FloorMap.Initialize(FilteredFloors);
        foreach (Vector2 spawn in data.enemySpawns) potentialEnemySpawns.Add(spawn);
        currentShopKeeperData = currentCavernData.ShopKeeperData;
        currentAbilityKeeperData = currentCavernData.AbilityKeeperData;
        if (currentCavernData.SpawnKeeper && data.keepers != null)
        {
            for (int i = 0; i < data.keepers.Count; i++)
            {
                keeperSpawns.Add(data.keeperPos[i]);
                KeeperData chosenData = i > 0 ? currentAbilityKeeperData : currentShopKeeperData;
                data.keepers[i].Initialize(chosenData, 0);
            }
        }

        foreach (KeyValuePair<Vector2, LightSource> light in data.lightSources)
        {
            light.Value.gameObject.name = $"Light {light.Key}";
            LightSources.Add(light.Key, light.Value);
        }
        GetTwinkleSize();
    }
    void CreateFloor(List<Vector2> tiles)
    {
        FloorTile FloorPrefab = currentCavernData.FloorTile;
        List<Vector2> currentFloor = tiles;
        exit = currentCavernBuilder.exit;
        foreach (Vector2 point in currentFloor)
        {
            FloorTile floor = Instantiate(FloorPrefab, point, Quaternion.identity, FloorGroup);
            floor.gameObject.name = $"Floor {point}";
            floor.Initialize(new Coords(point));
            FloorTiles.Add(point, floor);
        }
    }
    void FilterFloors()
    {
        foreach (KeyValuePair<Vector2, FloorTile> tile in FloorTiles)
        {
            if (treasureSpawns.Contains(tile.Key) || ObstacleTiles.Contains(tile.Key) || holeSpawns.Contains(tile.Key)) continue;
            FilteredFloors.Add(tile.Key, tile.Value);
        }
        foreach(KeyValuePair<Vector2, FloorTile> tile in FilteredFloors)
        {
            tile.Value.StoreCardinalNeighbors(FilteredFloors);
            tile.Value.StoreEightNeighbors(FilteredFloors);
        }
    }
    void CreateWalls()
    {
        WallTile WallPrefab = currentCavernData.WallTile;
        foreach (KeyValuePair<Vector2, FloorTile> tile in FloorTiles)
        {
            FloorTile floor = tile.Value;
            floor.StoreEmptyNeighbors();
            if (floor.EmptyNeighbors.Count > 0)
            {
                foreach (Vector2 point in floor.EmptyNeighbors)
                {
                    WallTile wall = Instantiate(WallPrefab, point, Quaternion.identity, WallGroup);
                    wall.Initialize(new Coords(point));
                    WallTiles.Add(point, wall);
                    potentialKeeperSpawns.Add(wall);
                }
                floor.EmptyNeighbors.Clear();
            }
        }
        CreatePadding(WallPrefab);
    }
    void CreatePadding(WallTile WallPrefab)
    {
        int currentPad = 0;
        Dictionary<Vector2, WallTile> newWalls = new Dictionary<Vector2, WallTile>();
        Dictionary<Vector2, WallTile> oldWalls = new Dictionary<Vector2, WallTile>(WallTiles);
        Dictionary<Vector2, WallTile> tempWalls = new Dictionary<Vector2, WallTile>(WallTiles);
        while (currentPad <= padding)
        {
            foreach (KeyValuePair<Vector2, WallTile> tile in WallTiles)
            {
                if (newWalls.ContainsKey(tile.Key)) continue;
                WallTile wall = tile.Value;
                wall.StoreEmptyNeighbors();
                if (wall.EmptyNeighbors.Count > 0)
                {
                    foreach (Vector2 point in wall.EmptyNeighbors)
                    {
                        WallTile newWall = Instantiate(WallPrefab, point, Quaternion.identity, WallGroup);
                        newWall.Initialize(new Coords(point));
                        newWalls.Add(point, newWall);
                    }
                    wall.EmptyNeighbors.Clear();
                }
            }
            currentPad++;
        }
        foreach (KeyValuePair<Vector2, WallTile> newWall in newWalls)
            tempWalls.Add(newWall.Key, newWall.Value);
        foreach (KeyValuePair<Vector2, WallTile> tile in tempWalls)
            tile.Value.AssignBitmask();
        foreach (KeyValuePair<Vector2, WallTile> tile in newWalls)
            tile.Value.gameObject.SetActive(false);
        CreateWallDecor(oldWalls);
    }
    void CreateFog()
    {
        FogTile FogPrefab = currentCavernData.FogTile;
        foreach (KeyValuePair<Vector2, FloorTile> tile in FloorTiles)
        {
            if (FogTiles.ContainsKey(tile.Key)) continue;
            FogTile fog = Instantiate(FogPrefab, FogGroup);
            fog.Initialize(tile.Value.Coords);
            fog.name = $"FogTile {tile.Key}";
            FogTiles.Add(tile.Key, fog);
            AllTiles.Add(tile.Key, tile.Value);
        }
        foreach (KeyValuePair<Vector2, WallTile> tile in WallTiles)
        {
            if (FogTiles.ContainsKey(tile.Key)) continue;
            FogTile fog = Instantiate(FogPrefab, FogGroup);
            fog.Initialize(tile.Value.Coords);
            fog.name = $"FogTile {tile.Key}";
            FogTiles.Add(tile.Key, fog);
            AllTiles.Add(tile.Key, tile.Value);
        }
        foreach (TTile tile in AllTiles.Values)
        {
            tile.StoreCardinalNeighbors(FloorTiles);
            tile.StoreEightNeighbors(FloorTiles);
        }
    }
    void CreateDecor()
    {
        int decorSpawnRate = currentCavernData.DecorSpawnRate;
        int interactiveCount = currentCavernData.InteractiveAmount;
        FloorDecoration DecorPrefab = currentCavernData.DecorationTile;
        List<Vector2> spawns = new List<Vector2>();
        foreach (Vector2 tile in FloorTiles.Keys) spawns.Add(tile);
        spawns.Shuffle();
        List<InteractableDecor> interactives = new List<InteractableDecor>();
        for (int d = 0; d < currentCavernData.InteractiveDecor.Length; d++) interactives.Add(currentCavernData.InteractiveDecor[d]);
        foreach (Vector2 tile in spawns)
        {
            if (treasureSpawns.Contains(tile)) continue;
            if (decorSpawnRate > Random.Range(0, 101))
            {
                if (tile == exit || ObstacleTiles.Contains(tile) || treasureSpawns.Contains(tile) || holeSpawns.Contains(tile)) continue;
                if (interactiveCount > 0 && interactives.Count > 0)
                {
                    int randomInteractive = Random.Range(0, interactives.Count);
                    InteractableDecor instance = Instantiate(interactives[randomInteractive], tile, Quaternion.identity, DecorGroup);
                    instance.Initialize();
                    InteractiveTiles.Add(tile, instance);
                    interactiveCount--;
                }
                else
                {
                    FloorDecoration instance = Instantiate(DecorPrefab, tile, Quaternion.identity, DecorGroup);
                    instance.GetSprite(false);
                }
            }
        }
    }
    void CreateCustomDecor()
    {
        int decorSpawnRate = currentCavernData.DecorSpawnRate;
        int interactiveCount = currentCavernData.InteractiveAmount;
        FloorDecoration DecorPrefab = currentCavernData.DecorationTile;
        List<Vector2> spawns = new List<Vector2>();
        foreach (Transform tile in currentCustomCavern.DecorPoints) spawns.Add(tile.position);
        spawns.Shuffle();
        List<InteractableDecor> interactives = new List<InteractableDecor>();
        for (int d = 0; d < currentCavernData.InteractiveDecor.Length; d++) interactives.Add(currentCavernData.InteractiveDecor[d]);
        foreach (Vector2 tile in spawns)
        {
            if (treasureSpawns.Contains(tile)) continue;
            if (decorSpawnRate > Random.Range(0, 101))
            {
                if (tile == exit || ObstacleTiles.Contains(tile) || treasureSpawns.Contains(tile) || holeSpawns.Contains(tile)) continue;
                if (interactiveCount > 0 && interactives.Count > 0)
                {
                    int randomInteractive = Random.Range(0, interactives.Count);
                    InteractableDecor instance = Instantiate(interactives[randomInteractive], tile, Quaternion.identity, DecorGroup);
                    instance.Initialize();
                    InteractiveTiles.Add(tile, instance);
                    interactiveCount--;
                }
                else
                {
                    FloorDecoration instance = Instantiate(DecorPrefab, tile, Quaternion.identity, DecorGroup);
                    instance.GetSprite(false);
                }
            }
        }
    }
    void CreateWallDecor(Dictionary<Vector2, WallTile> walls) 
    {
        FloorDecoration DecorPrefab = currentCavernData.DecorationTile;
        int wallDecorSpawnRate = currentCavernData.WallDecorSpawnRate;
        int[] backWalls = { 2, 8, 10, 11, 16, 18, 22, 24, 26, 27, 30, 31 };
        List<Vector2> potentialWalls = new List<Vector2>();
        int crackAmount = currentCavernData.CrackAmount;
        int crackCount = crackAmount;
        foreach (WallTile wall in walls.Values.Where(wall => backWalls.Contains(wall.bitmask)))
        {
            potentialWalls.Add(wall.CoordsPos);
            crackSpawns.Add(wall.CoordsPos);
        }
        potentialWalls.Shuffle();
        (Vector2 SW, Vector2 SE) dirs = (new Vector2().DownLeft(), new Vector2().DownRight());
        foreach (Vector2 wall in potentialWalls)
        {
            if (wallDecorSpawnRate > Random.Range(0, 101))
            {
                FloorDecoration instance = Instantiate(DecorPrefab, wall, Quaternion.identity, DecorGroup);
                instance.GetSprite(true);
            }
            if (crackAmount > 0)
            {
                if (potentialWalls.Contains(wall + dirs.SW) && potentialWalls.Contains(wall + dirs.SE))
                {
                    crackSpawns.Remove(wall);
                    continue;
                }
                if (crackCount > 0)
                {
                    SecretCrack instance = Instantiate(currentCavernData.CrackPrefab, wall, Quaternion.identity, ExtraGroup);
                    cracks.Add(wall, instance);
                    crackCount--;
                }
            }
        }
    }
    void RelocateCrack(Vector2 crackPos)
    {
        if (crackSpawns.Count > 0)
        {
            int choice = Random.Range(0, crackSpawns.Count);
            Vector2 newPos = crackSpawns[choice];
            SecretCrack crack = cracks[crackPos];
            if (!cracks.ContainsKey(newPos))
            {
                cracks.Add(newPos, crack);
                cracks.Remove(crackPos);
                crack.transform.position = newPos;
            }
        }
    }
    void CreateHoles(CustomCavern data)
    {
        if (data != null)
        {
            foreach (Vector2 pos in data.holeSpawns)
            {
                holeSpawns.Add(pos);
                HoleTile instance = Instantiate(currentCavernData.HoleTile, pos, Quaternion.identity, ObstacleGroup);
                holes.Add(pos, instance);
                instance.gameObject.name = $"Hole {pos}";
                FloorTile floor = FloorTiles[pos];
                floor.gameObject.layer = LayerMask.NameToLayer("Hole");
                floor.AddTileEffect(TileEffect.Hole);
                floor.gameObject.name = $"Hole Floor {pos}";
                ObstacleTiles.Add(pos);
            }
            return;
        }
        if (currentCavernData.HoleTile == null) return;
        List<(Vector2, WallTile)> remove = new List<(Vector2, WallTile)>();
        foreach (WallTile wall in WallTiles.Values.Where(wall => wall.bitmask == 0))
        {
            Vector2 pos = wall.CoordsPos;
            HoleTile hole = Instantiate(currentCavernData.HoleTile, pos, Quaternion.identity, ObstacleGroup);
            hole.gameObject.name = $"Hole {pos}";
            FloorTile floor = Instantiate(currentCavernData.FloorTile, pos, Quaternion.identity, FloorGroup);
            floor.Initialize(new Coords(pos));
            floor.gameObject.layer = LayerMask.NameToLayer("Hole");
            floor.AddTileEffect(TileEffect.Hole);
            floor.gameObject.name = $"Hole Floor {pos}";
            holeSpawns.Add(pos);
            holes.Add(pos, hole);
            AllTiles.Add(pos, floor);
            FloorTiles.Add(pos, floor);
            ObstacleTiles.Add(pos);
            remove.Add((pos, wall));
        }
        for (int i = remove.Count; i > 0; i--)
        {
            (Vector2 pos, WallTile go) w = remove[i - 1];
            WallTiles.Remove(w.pos);
            AllTiles.Remove(w.pos);
            Destroy(w.go.gameObject);
        }
    }
    void CreateObstacles()
    {
        ObstacleTile ObstaclePrefab = currentCavernData.ObstacleTile;
        int obstacleCount = currentCavernData.ObstacleAmount;
        if (obstacleCount == 0) return;
        List<Vector2> potentialSpawns = new List<Vector2>();
        foreach (KeyValuePair<Vector2, FloorTile> floor in FloorTiles)
            if (floor.Value.CardinalFloorNeighbors.Count == 4 && !floor.Value.HasTileEffect(TileEffect.Hole)) potentialSpawns.Add(floor.Key);
        int added = 0;
        while ((added < obstacleCount) && potentialSpawns.Count > 0)
        {
            potentialSpawns.Shuffle();
            Vector2 pos = potentialSpawns[0];
            if (exit == pos || start == pos) { potentialSpawns.RemoveAt(0); continue; }
            bool diagonals = false;
            bool nearbyTreasure = false;
            foreach (Vector2 dir in GridDirections.EightDirs)
            {
                Vector2 check = pos + dir;
                if (treasureSpawns.Contains(check))
                {
                    potentialSpawns.RemoveAt(0);
                    nearbyTreasure = true;
                    break;
                }
            }
            if (nearbyTreasure) continue;
            foreach (Vector2 dir in GridDirections.Diagonals)
            {
                Vector2 check = pos + dir;
                if (WallTiles.ContainsKey(check))
                {
                    diagonals = true;
                    break;
                }
            }
            if (diagonals)
            {
                foreach (Vector2 dir in GridDirections.CardinalDirs)
                {
                    Vector2 check = pos + dir;
                    if (potentialSpawns.Contains(check)) potentialSpawns.Remove(check);
                }
                potentialSpawns.RemoveAt(0); 
                continue;
            }
            FloorTiles[pos].AddTileEffect(TileEffect.Barrier);
            ObstacleTile instance = Instantiate(ObstaclePrefab, pos, Quaternion.identity, ObstacleGroup);
            instance.Initialize(new Coords(pos));
            instance.gameObject.name = $"Obstacle {pos}";
            ObstacleTiles.Add(pos);
            potentialSpawns.RemoveAt(0);
            added++;
        }
    }
    void SpawnTreasure(GenericCavern generic) 
    {
        GenericCavernDataSO data = (GenericCavernDataSO)currentCavernData;
        List<Vector2> potentialSpawns = generic.GetTreasureSpawns();
        for (int i = 0; i < data.Chests.Length; i++)
        {
            if (potentialSpawns.Count == 0) 
            { 
                Debug.LogWarning("Ran out of chest spawns!");
                return; 
            }
            potentialSpawns.Shuffle();
            Vector2 pos = potentialSpawns[0];
            Container chosenChest = data.Chests[i];
            Container instance = Instantiate(chosenChest, pos, Quaternion.identity, ExtraGroup);
            if (chosenChest is ChestContainer chest)
            {
                treasureSpawns.Add(pos);
                if (cracks.ContainsKey(pos + Vector2.up)) RelocateCrack(pos + Vector2.up);
                foreach (Vector2 dir in GridDirections.EightDirs)
                {
                    Vector2 check = dir + pos;
                    if (holeSpawns.Contains(check))
                    {
                        HoleTile hole = holes[check];
                        FloorTile floor = FloorTiles[check];
                        floor.gameObject.layer = LayerMask.NameToLayer("Floor");
                        floor.RemoveTileEffect(TileEffect.Hole);
                        floor.gameObject.name = $"Previous Hole Floor {check}";
                        holeSpawns.Remove(check);
                        ObstacleTiles.Remove(check);
                        Destroy(hole.gameObject);
                        Debug.Log($"Plugged Hole: {check}");
                    }
                    if (potentialSpawns.Contains(check)) potentialSpawns.Remove(check);
                }
            }
            potentialSpawns.Remove(potentialSpawns[0]);
        }
    }
    void GetGenericEnemySpawns(GenericCavernDataSO data)
    {
        int amount = data.EnemyCount;
        potentialEnemySpawns = new List<Vector2>();
        foreach (FloorTile tile in FilteredFloors.Values.Where(whatever => Vector2.Distance(whatever.Coords.Pos, start) > data.enemyRange))
        {
            Vector2 pos = tile.Coords.Pos;
            if (potentialEnemySpawns.Contains(pos)) continue;
            potentialEnemySpawns.Add(pos);
            amount--;
        }
        if (amount > 0)
        {
            Debug.LogWarning($"Apparently not enough enemy spawns, remaining: {amount}");
            foreach (FloorTile tile in FilteredFloors.Values.Where(whatever => Vector2.Distance(whatever.Coords.Pos, start) > 2))
            {
                Vector2 pos = tile.Coords.Pos;
                if (potentialEnemySpawns.Contains(pos)) continue;
                potentialEnemySpawns.Add(pos);
                amount--;
                if (amount <= 0) return;
            }
        }
    }
    void SpawnKeepers()
    {
        int[] straightWalls = { 2, 10, 11, 18, 22, 26, 31 };
        List<WallTile> possibleTiles = new List<WallTile>();
        List<WallTile> chosenTiles = null;
        List<WallTile> lastResort = new List<WallTile>();
        foreach (WallTile tile in potentialKeeperSpawns.Where(tile => straightWalls.Contains(tile.bitmask)))
        {
            Vector2 pos = tile.Coords.Pos;
            if (cracks.ContainsKey(pos)) continue;
            possibleTiles.Add(tile);
        }
        int keeper = 0;
        for(int i = 0; i < currentCavernData.KeeperAmount; i++)
        {
            bool goodSpot = false;
            while (!goodSpot && possibleTiles.Count > 0)
            {
                possibleTiles.Shuffle();
                Vector2 pick = possibleTiles[0].Coords.Pos;
                goodSpot = true;
                foreach (Vector2 dir in GridDirections.CardinalDirs)
                {
                    Vector2 neighbor = dir + pick;
                    if (neighbor == exit) { lastResort.Add(possibleTiles[0]); possibleTiles.RemoveAt(0); goodSpot = false; break; }
                    if (neighbor == start) { lastResort.Add(possibleTiles[0]); possibleTiles.RemoveAt(0); goodSpot = false; break; }
                    if (treasureSpawns.Contains(neighbor)) { possibleTiles.RemoveAt(0); goodSpot = false; break; }
                }
                if (goodSpot) break;
            }
            if (lastResort.Count > 0 && !goodSpot)
            {
                chosenTiles = lastResort;
                lastResort.Shuffle();
            }
            else chosenTiles = possibleTiles;
            Keeper prefab = keeper > 0 ? abilityKeeperPrefab : shopKeeperPrefab;
            KeeperData data = keeper > 0 ? currentAbilityKeeperData : currentShopKeeperData;
            Keeper currentKeeper = Instantiate(prefab, chosenTiles[0].Coords.Pos, Quaternion.identity, ExtraGroup);
            currentKeeper.Initialize(data, chosenTiles[0].bitmask);
            keeperSpawns.Add(chosenTiles[0].Coords.Pos);
            chosenTiles.RemoveAt(0);
            keeper++;
        }
    }
    void CreateCamp(GenericCavern generic)
    {
        List<Vector2> potentialSpawns = new List<Vector2>();
        foreach (KeyValuePair<Vector2, FloorTile> floor in FloorTiles)
            if (floor.Value.CardinalFloorNeighbors.Count == 4 && !floor.Value.HasTileEffect(TileEffect.Hole)) potentialSpawns.Add(floor.Key);
        int added = 0;
        while ((added < 1) && potentialSpawns.Count > 0)
        {
            potentialSpawns.Shuffle();
            Vector2 pos = potentialSpawns[0];
            if (exit == pos || start == pos) { potentialSpawns.RemoveAt(0); continue; }
            bool diagonals = false;
            foreach (Vector2 dir in GridDirections.EightDirs)
            {
                Vector2 check = pos + dir;
                if (treasureSpawns.Contains(check))
                {
                    potentialSpawns.RemoveAt(0);
                    break;
                }
            }
            foreach (Vector2 dir in GridDirections.Diagonals)
            {
                Vector2 check = pos + dir;
                if (WallTiles.ContainsKey(check))
                {
                    diagonals = true;
                    break;
                }
            }
            if (diagonals)
            {
                foreach (Vector2 dir in GridDirections.CardinalDirs)
                {
                    Vector2 check = pos + dir;
                    if (potentialSpawns.Contains(check)) potentialSpawns.Remove(check);
                }
                potentialSpawns.RemoveAt(0);
                continue;
            }
            FloorTiles[pos].AddTileEffect(TileEffect.Barrier);
            CampSite instance = Instantiate(CampSitePrefab, pos, Quaternion.identity, ObstacleGroup);
            instance.gameObject.name = $"Campfire";
            ObstacleTiles.Add(pos);
            potentialSpawns.RemoveAt(0);
            added++;
        }
        if (added == 0)
        {
            potentialSpawns.Clear();
            GenericCavernDataSO data = (GenericCavernDataSO)currentCavernData;
            potentialSpawns = generic.GetTreasureSpawns();
            if (potentialSpawns.Count == 0)
            {
                Debug.LogWarning("Ran out of camp spawns!");
                return;
            }
            potentialSpawns.Shuffle();
            Vector2 pos = potentialSpawns[0];
            CampSite instance = Instantiate(CampSitePrefab, pos, Quaternion.identity, ExtraGroup);
            treasureSpawns.Add(pos);
            foreach (Vector2 dir in GridDirections.EightDirs)
            {
                Vector2 check = dir + pos;
                if (holeSpawns.Contains(check))
                {
                    HoleTile hole = holes[check];
                    FloorTile floor = FloorTiles[check];
                    floor.gameObject.layer = LayerMask.NameToLayer("Floor");
                    floor.RemoveTileEffect(TileEffect.Hole);
                    floor.gameObject.name = $"Previous Hole Floor {check}";
                    holeSpawns.Remove(check);
                    ObstacleTiles.Remove(check);
                    Destroy(hole.gameObject);
                    Debug.Log($"Plugged Hole: {check}");
                }
                if (potentialSpawns.Contains(check)) potentialSpawns.Remove(check);
            }
            potentialSpawns.Remove(potentialSpawns[0]);
        }
    }
    void GetTwinkleSize()
    {
        var shape = Twinkles.shape;
        float lowestX = 500;
        float highestX = 0;
        float lowestY = 500;
        float highestY = 0;
        foreach(Vector2 wall in WallTiles.Keys)
        {
            if (wall.x < lowestX) lowestX = wall.x;
            if (wall.x > highestX) highestX = wall.x;
            if (wall.y < lowestY) lowestY = wall.y;
            if (wall.y > highestY) highestY = wall.y;
        }
        shape.scale = new Vector2((Mathf.Abs(lowestX) + Mathf.Abs(highestX)) + 6, (Mathf.Abs(lowestY) + Mathf.Abs(highestY)) + 6);
        Vector2 pos = new Vector2((lowestX + highestX) * .5f, (lowestY + highestY) * .5f);
        shape.position = pos;
    }
    public void CreateMiniMap()
    {
        Minimap.allGroup.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        int highestX = 0;
        int highestY = 0;
        if (Minimap.mapPool == null) Minimap.Initialize();
        foreach (KeyValuePair<Vector2, FloorTile> floor in FloorTiles)
        {
            Minimap.StoreMapTile(floor.Key);
            Minimap.InitializeTile(floor.Key, MapTile.Floor);
        }
        foreach (KeyValuePair<Vector2, WallTile> wall in WallTiles)
        {
            Minimap.StoreMapTile(wall.Key);
            Minimap.InitializeTile(wall.Key, MapTile.Wall);
            if (wall.Key.x > highestX) highestX = (int)wall.Key.x;
            if (wall.Key.y > highestY) highestY = (int)wall.Key.y;
        }
        Minimap.InitializeTile(exit, MapTile.Exit);
        for(int i = 0; i < currentCavernData.KeeperAmount; i++)
        {
            Minimap.InitializeTile(keeperSpawns[i], MapTile.Shop);
        }
        Vector2 offset = new Vector2(-highestX, highestY * -1);
        Minimap.allGroup.GetComponent<RectTransform>().anchoredPosition += offset;
    }
    public void ApplyLight(Vector2 pos, float intensity, Color color)
    {
        FogTile tile = FogTiles[pos];
        tile.Visible = true;
        if (!tile.Explored)
        {
            tile.UpdateExplored();
            Minimap.RevealTile(pos);
        }
        tile.UpdateVisibility(intensity, color);
    }
    public Vector2 GetEnemySpawn()
    {
        if (potentialEnemySpawns.Count == 0) return new Vector2(100, 100);
        potentialEnemySpawns.Shuffle();
        Vector2 chosen = potentialEnemySpawns[0];
        potentialEnemySpawns.RemoveAt(0);
        return chosen;
    }
}
public static class FloorMap
{
    public static Dictionary<Vector2, int> PlayerMap;
    public static Dictionary<Vector2, int> FleeMap;
    static Queue<DjikstraNode> searchList = new Queue<DjikstraNode>();
    static Dictionary<Vector2, int> searched = new Dictionary<Vector2, int>();

    public static Dictionary<Vector2, DNode> WeightMap;
    public static Dictionary<Vector2, FloorTile> FloorTiles;
    public static FloorGenerator generator;

    public static void Initialize(Dictionary<Vector2, FloorTile> Floors)
    {
        WeightMap = new Dictionary<Vector2, DNode>();
        PlayerMap = new Dictionary<Vector2, int>();
        FleeMap = new Dictionary<Vector2, int>();
        FloorTiles = new Dictionary<Vector2, FloorTile>(Floors);
        CreateWeightMap();
    }
    public static void CreateWeightMap()
    {
        foreach (KeyValuePair<Vector2, FloorTile> tile in FloorTiles)
        {
            Vector2 pos = tile.Key;
            DNode point = new DNode(pos);
            point.weight = tile.Value.GetWeight();
            WeightMap.Add(pos, point);
        }
    }
    public static void CreateDjikstra(Vector2 start)
    {
        PlayerMap.Clear();
        FleeMap.Clear();
        searchList.Clear();
        searched.Clear();
        searchList.Enqueue(new DjikstraNode(start, 0));
        while (searchList.Count > 0)
        {
            DjikstraNode curNode = searchList.Dequeue();
            Vector2 cur = curNode.pos;
            if (searched.ContainsKey(cur)) continue;
            searched.Add(cur, curNode.value);
            PlayerMap.Add(cur, curNode.value);
            FleeMap.Add(cur, (int)(curNode.value * -1.2f));
            foreach(Vector2 dir in GridDirections.CardinalDirs)
            {
                Vector2 check = cur + dir;
                if (!searched.ContainsKey(check) && FloorTiles.ContainsKey(check))
                {
                    DjikstraNode node = new DjikstraNode(check, curNode.value + 1);
                    searchList.Enqueue(node);
                }
            }
        }
    }
}
public class DjikstraNode
{
    public Vector2 pos;
    public int value;
    public DjikstraNode(Vector2 pos, int distance)
    {
        this.pos = pos;
        value = distance;
    }
}
