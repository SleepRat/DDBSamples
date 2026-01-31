using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ToggleAbility : ActiveAbility
{
    public int attackValue;
    public int effectValue;
    public AttackType attackType;
    public ElementStatus elementType;
    public bool toggledOn;

    public ToggleAbility(ToggleAbilitySO data, Entity host) : base(data, host)
    {
        this.attackValue = data.attackValue;
        this.effectValue = data.effectValue;
        this.attackType = data.attackType;
        this.elementType = data.elementType;
    }

    public abstract void Toggle();
    protected abstract void Deactivate();
}
