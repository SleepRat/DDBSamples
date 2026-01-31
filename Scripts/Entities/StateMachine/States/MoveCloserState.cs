using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveCloserState : State
{
    public Entity target;
    Queue<Vector2> movePlan = new Queue<Vector2>();
    public MoveCloserState(StateMachine sm, Entity target) : base(sm) 
    {
        this.target = target;
        if (target != null) movePlan = host.Navigator.MovementPlan(host.position, target.position);
    }

    public override void Enter()
    {
        if (target == null || movePlan.Count > 30 || movePlan.Count == 0) { sm.SwitchState(new ThinkingState(sm, true)); return; }
        Vector2 nextPos = movePlan.Dequeue();
        CheckNextPosition(nextPos);
    }
    public override void NextPhase()
    {
        sm.SwitchState(new ThinkingState(sm));
    }
    void CheckNextPosition(Vector2 pos)
    {
        if (CollisionCheck.Entity(pos + host.position, out Entity collided))
        {
            sm.SwitchState(new ThinkingState(sm, true)); 
            return; 
        }
        else host.Movement.Move(pos);
    }
}
