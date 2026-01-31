using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZapAbility : DamageAbility
{
    public ZapAbility(DamageAbilitySO data, Entity host) : base(data, host) { }
    public override void Cast(Vector2 targetPos, out Entity target)
    {
        base.Cast(targetPos, out target);
        if (target == null) return;
        host.Combat.AbilityAttack(this, target);
        if (GameManager.Instance.displayTutTips) TutorialManager.Instance.CheckBox(TutTip.Abilities, 0);
        //SoundManager.Instance.PlaySound("Zap", SoundType.Magic, 1f, true);
        SoundManager.Instance.PlaySound(SoundName, SoundType, 1f, true);
    }
}
