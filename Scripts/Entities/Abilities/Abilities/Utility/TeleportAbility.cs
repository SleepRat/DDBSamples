using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportAbility : ActiveAbility
{
    public TeleportAbility(ActiveAbilitySO data, Entity host) : base(data, host) { }
    public override void Perform(Vector2 targetPos, Entity target)
    {
        SoundManager.Instance.PlaySound("Teleport", SoundType.Magic, 1, true);
        host.Abilities.CastSpell(Visual, host.position, GameManager.Instance.AbilitiesGroup, false, out AbilityVisual _);
        FloorMap.FloorTiles[host.position].RemoveTileEffect(TileEffect.Entity);
        FloorMap.FloorTiles[targetPos].AddTileEffect(TileEffect.Entity);
        host.transform.position = targetPos;
        host.position = targetPos;
        host.GetVision();
    }
}
