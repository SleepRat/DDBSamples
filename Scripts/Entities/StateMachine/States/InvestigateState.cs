using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InvestigateState : State
{
    Entity target;
    Vector2 start = new Vector2(100, 100);
    Vector2 lastSpotted;
    Queue<Vector2> plan;
    int attempts = 0;
    public InvestigateState(StateMachine sm, RecognizedEntity target) : base(sm) 
    {
        this.target = target.identity;
        lastSpotted = target.lastSeenPosition;
        if (lastSpotted == Vector2.zero && this.target is PlayerEntity player) lastSpotted = player.position;
        host.currentInvestigations--;
        host.investigations.RemoveLast();
        start = host.position;
        plan = host.Navigator.MovementPlan(start, lastSpotted);
        host.Renderer.UpdateColor(Color.magenta);
    }
    public override void Enter()
    {
        if (host.SeesEnemy() || Vector2.Distance(start, lastSpotted) <= .5 || plan == null || plan.Count == 0) { sm.SwitchState(new ThinkingState(sm)); return; }
        Vector2 nextPos = plan.Dequeue();
        if (CollisionCheck.Entity(host.position + nextPos, out _)) { sm.SwitchState(new ThinkingState(sm)); }
        else host.Movement.Move(nextPos);
    }
    public override void NextPhase()
    {
        if (host.Stats.stamina > 0 && plan.Count > 1) Enter();
        else sm.Finish("Ran out of Stamina during investigation");
    }
}
