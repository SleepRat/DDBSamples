using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.VirtualTexturing;

public class FleeState : State
{
    public FleeState(StateMachine sm) : base(sm) { }

    public override void Enter()
    {
        Vector2 curPos = host.position;
        Vector2 best = Vector2.zero;
        if (!FloorMap.FleeMap.ContainsKey(curPos))
        {
            sm.currentState = null; 
            return;
        }
        int lowest = FloorMap.FleeMap[curPos];
        for (int i = 0; i < 2; i++)
        {
            foreach (Vector2 dir in GridDirections.CardinalDirs)
            {
                Vector2 check = curPos + dir;
                if (CollisionCheck.Entity(check, out _)) continue;
                if (FloorMap.FleeMap.ContainsKey(check))
                {
                    if (FloorMap.FleeMap[check] < lowest)
                    {
                        lowest = FloorMap.FleeMap[check];
                        best = dir;
                    }
                }
            }
        }
        if (best == Vector2.zero) { sm.cornered = true; sm.SwitchState(new ThinkingState(sm)); }
        else host.Movement.Move(best);
    }
    public override void NextPhase()
    {
        sm.SwitchState(new ThinkingState(sm));
    }
}
