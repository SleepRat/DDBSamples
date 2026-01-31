using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeGenericAttackState : AttackState
{
    public MeleeGenericAttackState(StateMachine sm, Entity target) : base(sm, target) { }
    public override void Enter()
    {
        if (host.Stats.stamina == 0) { sm.SwitchState(new ThinkingState(sm, true)); return; }
        bool shocked = sm.host.Stats.HasEffect(StatusEffect.Shocked);
        if (!shocked && host.Stats.SpendStamina(1))
        {
            host.Renderer.FlipSprites(target.position); //If target is on the left, flipsprites = true
            host.Combat.Attack(target); 
        }
        else sm.SwitchState(new ThinkingState(sm, true));
    }
    public override void NextPhase()
    {
        if (host.Stats.SpendStamina(1)) host.Combat.Attack(target);
        else sm.SwitchState(new ThinkingState(sm, true));
    }
}
