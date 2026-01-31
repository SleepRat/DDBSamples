using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PriestessAttackState : AttackState
{
    PriestessEntity boss;
    Queue<MoveBase> movePlan = new Queue<MoveBase>();
    List<Point> tilesToTarget;
    bool tooClose;
    List<ActiveAbility> abilities;
    List<ActiveAbility> abilityPool;

    int attackCost;
    bool shocked;
    public PriestessAttackState(StateMachine sm, Entity target) : base(sm, target)
    {
        boss = host as PriestessEntity;
        this.target = target;
        abilities = host.Abilities.abilities;
        abilityPool = new List<ActiveAbility>(abilities);
    }

    public override void Enter()
    {
        if (GameManager.playerEntity == null || GameManager.playerEntity.dead) { sm.Finish("Player is dead"); return; }
        tilesToTarget = LineOfSight.SuperCoverLine(host.position, target.position, host.preferredRange);
        tooClose = !tilesToTarget[tilesToTarget.Count - 1].pastRange; 
        if (TryTeleport()) { sm.SwitchState(new ThinkingState(sm, true)); return; }
        if (TryAbility()) return;
        sm.SwitchState(new ThinkingState(sm, true));
    }
    bool TryTeleport()
    {
        if (!tooClose) return false;
        boss.Teleport(Vector2.zero);
        return true;
    }
    bool TryAbility()
    {
        abilityPool.Shuffle();
        for (int a = 0; a < abilityPool.Count; a++)
        {
            ActiveAbility ability = abilityPool[a];
            if (ability.cooldown <= 0)
            {
                if (ability.targetAllies && ability is BuffAbility buff)
                {
                    List<Entity> friends = boss.nearbyFriends;
                    if (friends.Count == 0) continue;
                    foreach (Entity friend in friends)
                    {
                        if (buff.Prerequisites(friend))
                        {
                            AbilityPackage package = new AbilityPackage(ability, friend, friend.position);
                            sm.SwitchState(new TelegraphState(sm, package));
                            return true;
                        }
                    }
                    continue;
                }
                else if (ability is SummonAbility summon)
                {
                    if (boss.summonCount > 0)
                    {
                        if (!boss.cloned) continue;
                        else if (boss.summonCount > 1) continue;
                    }
                    int index = 0;
                    for (int i = 0; i < boss.TeleportPoints.Count; i++)
                    {
                        if ((Vector3)boss.position == boss.TeleportPoints[i].position) index = i;
                    }
                    Vector2 pos = Vector2.zero;
                    switch (index)
                    {
                        case 0: pos = Vector2.right; break;
                        case 1: pos = Vector2.left; break;
                        case 2: pos = Vector2.down; break;
                        case 3: pos = Vector2.up; break;
                    }
                    if (CollisionCheck.Entity(boss.position + pos, out Entity _)) pos += pos;
                    AbilityPackage package = new AbilityPackage(ability, target, pos + boss.position);
                    sm.SwitchState(new TelegraphState(sm, package));
                    return true;
                }
                else
                {
                    AbilityPackage package = new AbilityPackage(ability, target, target.position);
                    sm.SwitchState(new TelegraphState(sm, package));
                    return true;
                }
            }
        }
        return false;
    }
}
