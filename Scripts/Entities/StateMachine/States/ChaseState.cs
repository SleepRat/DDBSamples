using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChaseState : State
{
    public Entity target;
    Queue<Vector2> movePlan = new Queue<Vector2>();
    public ChaseState(StateMachine sm, Entity target) : base(sm) 
    { 
        this.target = target;
        if (target != null) movePlan = host.Navigator.MovementPlan(host.position, target.position);
    }

    public override void Enter()
    {
        if (movePlan.Count > 15 || movePlan.Count == 0) { sm.SwitchState(new ThinkingState(sm, true)); return; }
        Vector2 nextPos = movePlan.Dequeue();
        CheckNextPosition(nextPos);
    }
    public override void NextPhase()
    {
        bool inRange = Vector2.Distance(host.position, target.position) <= host.attackRange;
        if (inRange) sm.AttackState(target);
        else if (host.Stats.stamina > 0 && movePlan.Count > 1) CheckNextPosition(movePlan.Dequeue());
        else sm.SwitchState(new ThinkingState(sm));
    }
    void CheckNextPosition(Vector2 pos)
    {
        if (CollisionCheck.Entity(pos + host.position, out Entity collided))
        {
            if (collided.CreatureType != host.CreatureType)
            {
                if (host.CreatureType == CreatureType.Ally && collided.CreatureType == CreatureType.Player) { sm.Finish("Trying to run into master"); return; }
                target = collided;
                sm.AttackState(target);
            }
            else { sm.SwitchState(new ThinkingState(sm, true)); return; }
        }
        else host.Movement.Move(pos);
    }
}
