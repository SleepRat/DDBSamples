using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CaltropsAbility : TrapAbility
{
    TrapAbilitySO data;
    public CaltropsAbility(TrapAbilitySO data, Entity host) : base(data, host)
    {
        //host.Stats.OnCoreStatChange += UpdateInstances;
        this.data = data;
        BuildDescription();
    }

    public override void ActivateTrap(Trap instance)
    {
        base.ActivateTrap(instance);
        if (activeInstances.Count == max) UI.equippedUI.Disable();
        instance.damage = Mathf.CeilToInt(host.Stats.precision * .5f) + host.level;
        instance.effectChance = host.Stats.precision + host.Stats.focus;
    }
    void BuildDescription()
    {
        Description = data.Description;
        Description += $"\n) DAMAGE: {Mathf.CeilToInt(host.Stats.precision * .5f) + host.level}\n";
        Description += $") BLEED -1- { 25 + host.Stats.precision + host.Stats.focus}%";
    }
    public override void UpdateInstances(StatType stat)
    {
        if (stat == StatType.Precision)
        {
            foreach (Trap instance in activeInstances)
            {
                instance.damage = Mathf.CeilToInt(host.Stats.precision * .5f) + host.level;
                instance.effectChance = host.Stats.precision + host.Stats.focus;
            }
            BuildDescription();
        }
        else if (stat == StatType.Focus)
        {
            foreach (Trap instance in activeInstances)
            {
                instance.effectChance = host.Stats.precision + host.Stats.focus;
            }
            BuildDescription();
        }
    }
    public override void UpdateDescription()
    {
        BuildDescription();
    }
}
