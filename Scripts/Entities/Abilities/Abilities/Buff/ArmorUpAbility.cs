using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmorUpAbility : BuffAbility
{
    PlayerEntity player;
    public ArmorUpAbility(BuffAbilitySO data, Entity host) : base(data, host) { player = (PlayerEntity)host; }

    public override void Perform()
    {
        player.Stats.defenseBonus += Mathf.CeilToInt(player.Stats.power * .5f);
        player.PlayerStatus.UpdateDefense();
        host.Abilities.CastSpell(Visual, host.position, host.TelegraphTransform, trackTarget, out AbilityVisual _);
        //host.Renderer.HealEffect(player.Stats.POW, Color.gray, false);
        SoundManager.Instance.PlaySound("Buff", SoundType.Magic, 1f, true);
    }
    public override bool Prerequisites(Entity target) { return true; }
}
