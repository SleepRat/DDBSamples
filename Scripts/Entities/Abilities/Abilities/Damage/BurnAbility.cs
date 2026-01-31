using System.Collections.Generic;
using UnityEngine;

public class BurnAbility : DamageAbility
{
    public BurnAbility(DamageAbilitySO data, Entity host) : base(data, host) { }
    public override void Perform(Vector2 targetPos, Entity target)
    {
        host.Combat.AbilityAttack(this, target);
        //SoundManager.Instance.PlaySound("Burn", SoundType.Magic, 1f, true);
        SoundManager.Instance.PlaySound(SoundName, SoundType, 1f, true);
    }
}
