using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicArmorAbility : ToggleAbility
{
    int addedDefense;
    EntityStatus s;
    public MagicArmorAbility(ToggleAbilitySO data, Entity host) : base(data, host) { s = host.Stats; }
    public override void Cast()
    {
        Toggle();
    }
    public override void Toggle()
    {
        if (!toggledOn)
        {
            if (!s.AddManaStrain(cost)) return;
            SoundManager.Instance.PlaySound("Shield", SoundType.Magic, 1f, true);
            if (UI != null) UI.ToggleActive();
            toggledOn = true;
            host.OnDeath += Deactivate;
            addedDefense = Mathf.RoundToInt(s.focus * .5f);
            s.AdjustStat(StatType.Defense, addedDefense);
            s.AdjustStat(StatType.MagDefense, addedDefense);
            if(s is PlayerStatus player) player.UpdateStatUI();
            s.OnCoreStatChange += StatUpdate;
        }
        else Deactivate();
    }
    protected override void Deactivate()
    {
        SoundManager.Instance.PlaySound("Deactivate", SoundType.Magic, 1f, false);
        s.AdjustStat(StatType.Defense, -addedDefense);
        s.AdjustStat(StatType.MagDefense, -addedDefense);
        if (s is PlayerStatus player) player.UpdateStatUI();
        cooldown = currentCoolDown;
        if (UI != null) UI.ToggleActive();
        toggledOn = false;
        s.RemoveManaStrain(cost);
        s.OnCoreStatChange -= StatUpdate;
        host.OnDeath -= Deactivate;
    }
    void StatUpdate(StatType statChange)
    {
        if (statChange != StatType.Focus) return;
        s.AdjustStat(StatType.Defense, -addedDefense);
        s.AdjustStat(StatType.MagDefense, -addedDefense);
        s.AdjustStat(StatType.EffectResistance, -addedDefense);

        addedDefense = Mathf.RoundToInt(s.focus * .5f);
        s.AdjustStat(StatType.Defense, addedDefense);
        s.AdjustStat(StatType.MagDefense, addedDefense);
        s.AdjustStat(StatType.EffectResistance, addedDefense);
        if (s is PlayerStatus player) player.UpdateStatUI();
    }
}
