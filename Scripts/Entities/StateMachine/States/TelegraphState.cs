using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TelegraphState : State
{
    ActiveAbility ability;
    Entity target;
    Vector2 targetPos;
    bool telegraphed;

    Entity abilityTarget;
    Vector2 telegraphPos;
    int castingHash = Animator.StringToHash("Casting");
    public TelegraphState(StateMachine sm, AbilityPackage package) : base(sm)
    {
        ability = package.ability;
        target = package.target;
        targetPos = package.targetPos;
    }
    
    public override void Enter()
    {
        if (telegraphed)
        {
            Vector2 targetPos;
            if (ability == null) CancelCasting();
            if (abilityTarget == null && ability.trackTarget)
            {
                CancelCasting();
                host.trackedTargets.Clear();
                host.OnLostTarget -= LostTarget;
                return;
            }
            targetPos = ability.trackTarget ? abilityTarget.position : telegraphPos;

            ability.Cast(targetPos, out _);
            CancelCasting();
        }
        else BeginTelegraph(ability.trackTarget);
    }
    void BeginTelegraph(bool track)
    {
        CollisionCheck.Entity(targetPos, out Entity _target);
        abilityTarget = _target;
        if (track && abilityTarget == null) { CancelCasting(); return; }
        telegraphPos = targetPos;
        ability.Cast(telegraphPos, out _);
        SoundManager.Instance.PlaySound("Tele", SoundType.Magic, .7f, true);
        host.Renderer.PartsAnimator.SetBool(castingHash, true);
        if (track && abilityTarget != null && !host.trackedTargets.Contains(abilityTarget))
        {
            host.trackedTargets.Add(abilityTarget);
            host.OnLostTarget += LostTarget;
        }
        if (abilityTarget != null) abilityTarget.OnDeath += CancelCasting;
        host.OnDeath += CancelCasting;
        telegraphed = true;
        sm.Finish("Telegraphing");
    }
    public void CancelCasting()
    {
        host.GetVision();
        ability.displayingArea = false;
        host.Abilities.RemoveTelegraph();
        host.Renderer.PartsAnimator.SetBool(castingHash, false);
        host.Abilities.ClearAttackArea();
        telegraphed = false;
        if (abilityTarget != null)
        {
            abilityTarget.OnDeath -= CancelCasting;
            if (host.trackedTargets.Contains(abilityTarget))
            {
                host.trackedTargets.Remove(abilityTarget);
                host.OnLostTarget -= LostTarget;
            }
            abilityTarget = null;
        }
        host.OnDeath -= CancelCasting;
        sm.SwitchState(new ThinkingState(sm, true));
    }
    void LostTarget(Entity trackedTarget)
    {
        if (trackedTarget == abilityTarget)
        {
            host.OnLostTarget -= LostTarget;
            CancelCasting();
        }
    }
}
