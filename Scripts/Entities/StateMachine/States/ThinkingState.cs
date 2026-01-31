using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThinkingState : State
{
    int idleChance;
    bool pause;
    public ThinkingState(StateMachine sm) : base(sm) 
    {
        idleChance = host.idleChance;
    }
    public ThinkingState(StateMachine sm, bool pause) : base(sm)
    {
        idleChance = host.idleChance;
        this.pause = pause;
    }

    public override void Enter()
    {
        if (pause) { pause = false; sm.Finish("Forcing stop"); return; }
        if (host.SeesEnemy())
        {
            if (host.Stats.HasEffect(StatusEffect.Terrified)) 
            { 
                sm.SwitchState(new FleeState(sm));
                host.Renderer.UpdateColor(Color.cyan);
                return; 
            }
            Entity target = FindClosestEnemy();
            if (target == null)
            {
                host.Renderer.UpdateColor(Color.yellow);
                sm.Finish("Thought we saw enemy");
                return;
            }
            bool inRange = Vector2.Distance(host.position, target.position) <= host.attackRange;
            if (!inRange) sm.SwitchState(new ChaseState(sm, target));
            else sm.AttackState(target);
        }
        else if (host.investigations.Count > 0 && !host.HasState(NPCState.Retreating))
            sm.SwitchState(new InvestigateState(sm, host.investigations.Last.Value));
        else
        {
            host.Renderer.UpdateColor(host.neutralColor);
            IdleActivity();
        }
    }
    void IdleActivity()
    {
        if (RPGUtils.RollD100(idleChance)) sm.Finish("Idling");
        else sm.SwitchState(new WanderState(sm));
    }
    Entity FindClosestEnemy()
    {
        Entity closest = null;
        float least = 100;
        foreach (Entity entity in host.nearbyEnemies)
        {
            float distance = Vector2.Distance(host.position, entity.position);
            if (distance < least)
            {
                closest = entity;
                least = distance;
            }
        }
        return closest;
    }

}
