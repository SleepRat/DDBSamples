using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BuffAbility : ActiveAbility
{
    public int attackValueIncrease;
    public int effectValueIncrease;
    public int duration;
    public int turnTimer;
    protected BuffAbility(BuffAbilitySO data, Entity host) : base(data, host) 
    { 
        this.attackValueIncrease = data.attackValueIncrease;
        this.effectValueIncrease = data.effectValueIncrease;
        this.duration = data.duration;
    }
    public virtual void Decrement() { }
    public virtual void Expire() { }
    public abstract bool Prerequisites(Entity target);
}
