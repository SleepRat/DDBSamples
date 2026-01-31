using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using UnityEngine;

public abstract class AttackState : State
{
    protected Entity target;
    public AttackState(StateMachine sm, Entity target) : base(sm)  { this.target = target; }
}
