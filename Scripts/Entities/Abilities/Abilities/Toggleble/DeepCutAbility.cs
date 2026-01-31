
public class DeepCutAbility : ToggleAbility
{
    bool hasBleed;
    int defaultEffectValue;
    int defaultDuration;
    WeaponItem usedWeapon;

    public DeepCutAbility(ToggleAbilitySO data, Entity host) : base(data, host) { }
    public override bool CanCast(PlayerEntity player)
    {
        if (player.Equipment.mainSet && host.Equipment.mainHand != null) return true;
        else return false;
    }
    public override void Cast() { Toggle(); }
    public override void Toggle() 
    {
        if (!toggledOn)
        {
            PlayerEntity player = host as PlayerEntity;
            if (host.Equipment.mainHand == null || !host.Equipment.mainSet)
            {
                SoundManager.Instance.PlaySound("Cant", SoundType.Interaction, 1f, true);
                player.GeneratePulse(.3f);
                return;
            }
            if (!host.Stats.AddManaStrain(cost))
            {
                player.GeneratePulse(.3f);
                player.Stats.ManaBar.CantFlash();
                SoundManager.Instance.PlaySound("Cant", SoundType.Interaction, 1f, true);
                return;
            }
            WeaponItem weapon = host.Equipment.mainHand;
            if (weapon.WeaponType != WeaponType.Melee) return;
            
            SoundManager.Instance.PlaySound("Tog", SoundType.Magic, 1f, true);
            toggledOn = true;
            if (UI != null) UI.ToggleActive();
            usedWeapon = weapon;
            host.Equipment.RemovedWeapon += Deactivate;
            host.OnDeath += Deactivate;
            if (usedWeapon.Elements.Count > 0)
            {
                for(int e = 0; e < usedWeapon.Elements.Count; e++)
                    if (usedWeapon.Elements[e].element == ElementType.Bleed)
                    {
                        hasBleed = true;
                        usedWeapon.Elements[e].duration += elementType.duration;
                        usedWeapon.Elements[e].baseChance += effectValue;
                        break;
                    }
            }
            else usedWeapon.Elements.Add(new ElementStatus(ElementType.Bleed, elementType.duration, effectValue));
            host.Combat.CreateDamagePackage();
            host.StatusEffects.OnWeaponAffectingStatusChange?.Invoke();
        }
        else Deactivate();
    }
    protected override void Deactivate()
    {
        SoundManager.Instance.PlaySound("Deactivate", SoundType.Magic, 1f, false);
        toggledOn = false;
        cooldown = currentCoolDown;
        if (UI != null) UI.ToggleActive();
        if (!hasBleed) usedWeapon.RemoveElement(elementType.element);
        else
        {
            foreach (ElementStatus status in usedWeapon.Elements)
            {
                if (status.element == ElementType.Bleed)
                {
                    status.baseChance -= effectValue;
                    status.duration -= elementType.duration;
                    break;
                }
            }
        }
        host.Combat.CreateDamagePackage();
        host.StatusEffects.OnWeaponAffectingStatusChange?.Invoke();
        usedWeapon = null;
        hasBleed = false;
        host.Stats.RemoveManaStrain(cost);
        host.Equipment.RemovedWeapon -= Deactivate;
        host.OnDeath -= Deactivate;
    }

    /*AddEffect(StatusEffect effect) currentEffects |= effect;
    RemoveEffect(StatusEffect effect) currentEffects &= ~effect;
    HasEffect(StatusEffect effect) (currentEffects & effect) != 0;*/
}
