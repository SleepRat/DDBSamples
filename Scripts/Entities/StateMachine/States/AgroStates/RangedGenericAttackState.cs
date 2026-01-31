using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RangedGenericAttackState : AttackState
{
    bool tooClose;
    public RangedGenericAttackState(StateMachine sm, Entity target) : base(sm, target) { }
    public override void Enter()
    {
        if (host.Stats.stamina == 0) { sm.SwitchState(new ThinkingState(sm, true)); return; }
        bool shocked = sm.host.Stats.HasEffect(StatusEffect.Shocked);
        List<Point> tilesToTarget = LineOfSight.SuperCoverLine(host.position, target.position, host.preferredRange);
        tooClose = !tilesToTarget[tilesToTarget.Count - 1].pastRange;
        if (!shocked)
        {
            List<Point> LOS = LineOfSight.SuperCoverLine(host.position, target.position, Mathf.CeilToInt(host.attackRange));
            foreach (Point point in LOS)
            {
                if (point.pos == host.position || point.pos == target.position) continue; 
                if (CollisionCheck.Entity(point.pos, out Entity entity))
                {
                    if (host.nearbyFriends.Contains(entity))
                    {
                        sm.SwitchState(new MoveCloserState(sm, target));
                        return;
                    }
                }
                else if (FloorGenerator.Instance.ObstacleTiles.Contains(point.pos))
                {
                    sm.SwitchState(new MoveCloserState(sm, target));
                    return;
                }
            }
            host.Renderer.FlipSprites(target.position);
            host.Stats.SpendStamina(1);
            host.Combat.Attack(target);
        }
        else sm.SwitchState(new ThinkingState(sm, true));
    }
    public override void NextPhase()
    {
        if (tooClose && !sm.cornered && host.Stats.stamina > 0) sm.SwitchState(new FleeState(sm));
        else if (host.Stats.SpendStamina(1)) host.Combat.Attack(target);
        else sm.SwitchState(new ThinkingState(sm, true));
    }
}
