using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    public NPCEntity host;
    public State currentState;
    [Header("Behaviors")]
    public AgroBehavior agroBehavior;
    [Header("Effects")]
    public bool cornered;

    public void Initialize()
    {
        QueueManager.Instance.AddToQueue(host);
    }
    public void AttackState(Entity target)
    {
        AttackState agroState = null;
        switch (agroBehavior)
        {
            case AgroBehavior.Melee: agroState = new MeleeGenericAttackState(this, target); break;
            case AgroBehavior.Ranged: agroState = new RangedGenericAttackState(this, target); break;
            case AgroBehavior.Caster: agroState = new CasterGenericAttackState(this, target); break;
            case AgroBehavior.Priestess: agroState = new PriestessAttackState(this, target); break;
        }
        SwitchState(agroState);
    }
    public void Run()
    {
        if (host.visible) host.GetVision();
        if (currentState == null) SwitchState(new ThinkingState(this));
        else currentState.Enter();
    }
    public void SwitchState(State nextState)
    {
        currentState = nextState;
        nextState?.Enter();
    }
    public void ContinueState()
    {
        if (currentState == null) Finish("No state to reattempt");
        else currentState.NextPhase();
    }
    public void Finish(string message)
    {
        host.TryEndTurn();
        if (GameManager.gameState == GameState.Enemy)
        {
            if (QueueManager.Instance.delayTurns) StartCoroutine(DelayEnd());
            else QueueManager.Instance.ProcessTurn();
        }
    }
    IEnumerator DelayEnd()
    {
        yield return new WaitForSeconds(1.5f);
        QueueManager.Instance.ProcessTurn();
    }
}
