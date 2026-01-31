using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WanderState : State
{
    Vector2 target = new Vector2(-100, -100);
    Vector2 lastPosition;
    public WanderState(StateMachine sm) : base(sm) 
    {
        NPCMovement movement = (NPCMovement)host.Movement;
        lastPosition = movement.lastPos;
    }
    public override void Enter()
    {
        Vector2 pick = GetRandomDirection();
        if (pick == Vector2.zero) { sm.Finish("Wander chose current position"); return; }
        host.Movement.Move(pick);
    }
    public override void NextPhase()
    {
        sm.currentState = null;
        sm.Finish("Wandered successfully");
    }
    Vector2 GetRandomDirection()
    {
        Dictionary<Vector2, FloorTile> floors = FloorGenerator.Instance.FilteredFloors;
        Vector2 curPos = host.position;
        Vector2 nextPos = Vector2.zero;
        List<Vector2> possible = new List<Vector2>(GridDirections.CardinalDirs);
        possible.Shuffle();
        for(int i = 0; i < possible.Count; i++)
        {
            Vector2 dir = possible[i];
            Vector2 check = curPos + dir;
            if (!floors.ContainsKey(check) || CollisionCheck.Entity(check, out _)) continue;
            nextPos = dir;
        }
        return nextPos;
    }
}
