using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CasterGenericAttackState : AttackState
{
    public CasterGenericAttackState(StateMachine sm, Entity target) : base(sm, target) { }
    public override void Enter()
    {
        if (host.Stats.mana == 0 && host.Stats.stamina == 0) { sm.SwitchState(new ThinkingState(sm, true)); return; }
        List<Point> tilesToTarget = LineOfSight.SuperCoverLine(host.position, target.position, host.preferredRange);
        bool tooClose = !tilesToTarget[tilesToTarget.Count - 1].pastRange;
        if (tooClose && !sm.cornered && host.Stats.stamina > 0) sm.SwitchState(new FleeState(sm));
        else if (host.Stats.mana > 0) sm.SwitchState(new CastState(sm, target));
        else sm.SwitchState(new ThinkingState(sm, true));
    }
}
