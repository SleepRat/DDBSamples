using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class State
{
    public StateMachine sm;
    public NPCEntity host;
    public State(StateMachine sm) 
    { 
        this.sm = sm; 
        host = sm.host;
    }
    public abstract void Enter();
    public virtual void NextPhase() { }
}
