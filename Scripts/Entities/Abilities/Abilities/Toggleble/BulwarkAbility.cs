using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulwarkAbility : ToggleAbility
{
    EntityStatus s;
    int addedDefense;
    public BulwarkAbility(ToggleAbilitySO data, Entity host) : base(data, host)  { s = host.Stats; }

    public override void Cast()
    {
        Toggle();
    }
    public override void Toggle()
    {
        if (!toggledOn)
        {
            if (!host.Stats.AddManaStrain(cost)) return;
            SoundManager.Instance.PlaySound("Tog", SoundType.Magic, 1f, true);
            if (UI != null) UI.ToggleActive();
            toggledOn = true;
            host.OnDeath += Deactivate;
            addedDefense = s.power;
            s.AdjustStat(StatType.Defense, addedDefense);
            s.AdjustStat(StatType.MagDefense, addedDefense);
            if (host.Stats is PlayerStatus player) player.UpdateStatUI();
            host.Stats.OnCoreStatChange += StatUpdate;
            host.Movement.movementInhibited = true;
        }
        else Deactivate();
    }
    protected override void Deactivate()
    {
        SoundManager.Instance.PlaySound("Deactivate", SoundType.Magic, 1f, false);
        cooldown = currentCoolDown;
        toggledOn = false;
        if (UI != null) UI.ToggleActive();
        s.AdjustStat(StatType.Defense, -addedDefense);
        s.AdjustStat(StatType.MagDefense, -addedDefense);
        if (host.Stats is PlayerStatus player) player.UpdateStatUI();
        host.Movement.movementInhibited = false;
        host.Stats.RemoveManaStrain(cost);
        host.Stats.OnCoreStatChange -= StatUpdate;
        host.OnDeath -= Deactivate;
    }
    void StatUpdate(StatType statChange)
    {
        if (statChange != StatType.Power) return;
        Debug.Log("Stat Update Called!!!");
        s.AdjustStat(StatType.Defense, -addedDefense);
        s.AdjustStat(StatType.MagDefense, -addedDefense);

        addedDefense = host.Stats.power;
        s.AdjustStat(StatType.Defense, addedDefense);
        s.AdjustStat(StatType.MagDefense, addedDefense);
        if (host.Stats is PlayerStatus player) player.UpdateStatUI();
    }
}
