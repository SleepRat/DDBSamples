using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.VirtualTexturing;

public class CastState : State
{
    Entity target;
    List<ActiveAbility> abilities;
    List<ActiveAbility> abilityPool;
    public CastState(StateMachine sm, Entity target) : base(sm)
    {
        this.target = target;
        abilities = host.Abilities.abilities;
        abilityPool = new List<ActiveAbility>(abilities);
    }
    public override void Enter()
    {
        abilityPool.Shuffle();
        for (int a = 0; a < abilityPool.Count; a++)
        {
            ActiveAbility ability = abilityPool[a];
            if (ability.cooldown <= 0)
            {
                if (ability.targetAllies && ability is BuffAbility buff)
                {
                    List<Entity> friends = host.nearbyFriends;
                    if (friends.Count == 0) continue;
                    foreach (Entity friend in friends)
                    {
                        if (friend == host) continue;
                        if (buff.Prerequisites(friend))
                        {
                            AbilityPackage package = new AbilityPackage(ability, friend, friend.position);
                            sm.SwitchState(new TelegraphState(sm, package));
                            return;
                        }
                    }
                    continue;
                }
                else
                {
                    AbilityPackage package = new AbilityPackage(ability, target, target.position);
                    sm.SwitchState(new TelegraphState(sm, package));
                    return;
                }
            }
        }
        sm.SwitchState(new ThinkingState(sm, true));
    }
}
