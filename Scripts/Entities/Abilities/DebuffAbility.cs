using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class DebuffAbility : ActiveAbility
{
    public bool markTarget;
    public int attackValueDecrease;
    public int effectValueDecrease;
    public List<StatChange> StatDecrease;

    public DebuffAbility(DebuffAbilitySO data, Entity host) : base(data, host)
    {
        this.markTarget = data.markTarget;
        this.attackValueDecrease = data.attackValueDecrease;
        this.effectValueDecrease = data.effectValueDecrease;
        this.StatDecrease = data.StatDecrease;
    }
}
