using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockToggleAbility : ToggleAbility
{
    PlayerEntity player;
    EntityStatus s;
    bool canceled;
    public BlockToggleAbility(ToggleAbilitySO data, Entity host) : base(data, host) 
    { 
       if(host is PlayerEntity player) this.player = player;
       s = host.Stats;
    }

    public override void Cast() { Toggle(); }
    public override bool CanCast(PlayerEntity player)
    {
        if (!player.Equipment.mainSet) return false;
        if (host.Equipment.utility != null && host.Equipment.utility.UtilityType == UtilityType.Shield) return true;
        return false;
    }
    public void OnBlock()
    {
        /*if (s.mana == 0) Deactivate();
        else s.SpendMana(1);*/
        Deactivate();
        //s.SpendMana(1);
    }

    public override void Toggle()
    {
        if (!toggledOn)
        {
            if (player && !host.Equipment.hasShield)
            {
                SoundManager.Instance.PlaySound("Cant", SoundType.Interaction, 1f, true);
                player.GeneratePulse(.3f);
                return;
            }
            if (!s.AddManaStrain(cost))
            {
                player.GeneratePulse(.3f);
                player.Stats.ManaBar.CantFlash();
                SoundManager.Instance.PlaySound("Cant", SoundType.Interaction, 1f, true);
                return;
            }
            SoundManager.Instance.PlaySound("Shield", SoundType.Magic, 1f, true);
            if (UI != null) UI.ToggleActive();
            toggledOn = true;
            host.Stats.AddTrait(Trait.Blocking);
            host.Renderer.Blocking(true);
            host.Stats.OnBlockDamage += OnBlock;
            host.Equipment.RemovedUtility += Deactivate;
            host.OnDeath += Deactivate;
        }
        else Cancel();
    }
    void Cancel()
    {
        SoundManager.Instance.PlaySound("Deactivate", SoundType.Magic, 1f, false);
        canceled = true;
        Deactivate();
        player.Stats.GainMana(cost, false);
    }
    protected override void Deactivate()
    {
        host.Stats.RemoveTrait(Trait.Blocking);
        host.Renderer.Blocking(false);
        if (!canceled) cooldown = currentCoolDown;
        if (UI != null) UI.ToggleActive();
        toggledOn = false;
        s.RemoveManaStrain(cost);
        host.Stats.OnBlockDamage -= OnBlock;
        host.Equipment.RemovedUtility -= Deactivate;
        host.OnDeath -= Deactivate;
        canceled = false;
    }
}
