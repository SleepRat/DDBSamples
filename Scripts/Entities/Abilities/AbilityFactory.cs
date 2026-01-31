using UnityEngine;

public static class AbilityFactory
{
    public static ActiveAbility CreateAbility(ActiveAbilitySO data, Entity host)
    {
        ActiveAbility ability;

        switch (data.Name)
        {
            //Buff
            case "ARMOR UP":
                ability = new ArmorUpAbility((BuffAbilitySO)data, host);
                break;
            case "CURE":
                ability = new CureAbility((BuffAbilitySO)data, host);
                break;
            case "DOUBLE TAP":
                ability = new DoubleTapAbility((BuffAbilitySO)data, host);
                break;
            case "HEAVY SWING":
                ability = new HeavySwingAbility((BuffAbilitySO)data, host);
                break;
            case "RESTORE":
                ability = new RestoreAbility((BuffAbilitySO)data, host);
                break;
            case "RUSH":
                ability = new RushAbility((BuffAbilitySO)data, host);
                break;
            //Debuff
            case "BLIND":
                ability = new BlindAbility((DebuffAbilitySO)data, host);
                break;
            case "DEBILITATE":
                ability = new DebilitateAbility((DebuffAbilitySO)data, host);
                break;
            case "MARK":
                ability = new MarkAbility((DebuffAbilitySO)data, host);
                break;
            //Damage
            case "BURN":
                ability = new BurnAbility((DamageAbilitySO)data, host);
                break;
            case "LUNGE":
                ability = new LungeAbility(data, host);
                break;
            case "MAGIC ARROW":
                ability = new MagicArrowAbility((DamageAbilitySO)data, host);
                break;
            case "MAGIC BLAST":
                ability = new MagicBlastAbility((DamageAbilitySO)data, host);
                break;
            case "MAGIC BOLT":
                ability = new MagicBoltAbility((DamageAbilitySO)data, host);
                break;
            case "ZAP":
                ability = new ZapAbility((DamageAbilitySO)data, host);
                break;
            //Summon
            case "TROGLING":
                ability = new SummonAbility((SummonAbilitySO)data, host);
                break;
            case "IMPLING":
                ability = new SummonAbility((SummonAbilitySO)data, host);
                break;
            //Toggleble
            case "BLOCK":
                ability = new BlockToggleAbility((ToggleAbilitySO)data, host);
                break;
            case "BULWARK":
                ability = new BulwarkAbility((ToggleAbilitySO)data, host);
                break;
            case "DEEP CUT":
                ability = new DeepCutAbility((ToggleAbilitySO)data, host);
                break;
            case "EXTENSION":
                ability = new ExtensionAbility((ToggleAbilitySO)data, host);
                break;
            case "LIGHT":
                ability = new LightAbility((ToggleAbilitySO)data, host);
                break;
            case "MAGIC ARMOR":
                ability = new MagicArmorAbility((ToggleAbilitySO)data, host);
                break;
            case "MAGIC SHIELD":
                ability = new MagicShieldAbility((ToggleAbilitySO)data, host);
                break;
            case "MAGIC WEAPON":
                ability = new MagicWeaponAbility((ToggleAbilitySO)data, host);
                break;
            //Traps
            case "CALTROPS":
                ability = new CaltropsAbility((TrapAbilitySO)data, host);
                break;
            //Utility
            case "DASH":
                ability = new DashAbility(data, host);
                break;
            case "HEAL":
                ability = new HealAbility(data, host);
                break;
            case "STRAIN":
                ability = new StrainAbility(data, host);
                break;
            case "TELEPORT":
                ability = new TeleportAbility(data, host);
                break;
            case "THINK":
                ability = new ThinkAbility(data, host);
                break;
            //Monster Exclusive Abilities
            case "HEATWAVE":
                ability = new MonsterHeatWaveAbility((DamageAbilitySO)data, host);
                break;
            default:
                Debug.Log($"Ability: {data.Name} does not exist in factory");
                return null;
        }
        return ability;
    }
    public static PassiveAbility CreatePassiveAbility(PassiveAbilitySO data, Entity host)
    {
        PassiveAbility ability;

        switch (data.Name)
        {
            case "AGILE":
                ability = new AgilePassiveAbility(data, host);
                break;
            case "ATHLETE":
                ability = new AthletePassiveAbility(data, host);
                break;
            case "BATTLE MAGE":
                ability = new BattleMagePassiveAbility(data, host);
                break;
            case "BOW TRAINING":
                ability = new BowTrainingPassiveAbility(data, host);
                break;
            case "CRITICAL":
                ability = new CriticalPassiveAbility(data, host);
                break;
            case "DAGGER TRAINING":
                ability = new DaggerTrainingPassiveAbility(data, host);
                break;
            case "DEXTROUS":
                ability = new DextrousPassiveAbility(data, host);
                break;
            case "FOCUSED":
                ability = new FocusedPassiveAbility(data, host);
                break;
            case "IMPACTFUL":
                ability = new ImpactfulPassiveAbility(data, host);
                break;
            case "MAGIC ARCHER":
                ability = new MagicArcherPassiveAbility(data, host);
                break;
            case "POWERFUL":
                ability = new PowerfulPassiveAbility(data, host);
                break;
            case "PRECISE":
                ability = new PrecisePassiveAbility(data, host);
                break;
            case "SCHOLAR":
                ability = new ScholarPassiveAbility(data, host);
                break;
            case "SPELL SHOCK":
                ability = new SpellShockPassiveAbility(data, host);
                break;
            case "STURDY":
                ability = new SturdyPassiveAbility(data, host);
                break;
            case "SHIELD TRAINING":
                ability = new ShieldTrainingPassiveAbility(data, host);
                break;
            case "STAFF TRAINING":
                ability = new StaffTrainingPassiveAbility(data, host);
                break;
            case "SWORD TRAINING":
                ability = new SwordTrainingPassiveAbility(data, host);
                break;
            case "WAND TRAINING":
                ability = new WandTrainingPassiveAbility(data, host);
                break;
            case "WORLDLY":
                ability = new WorldlyPassiveAbility(data, host);
                break;

            default:
                Debug.LogWarning($"PassiveAbility: {data.Name} does not exist in factory");
                return null;
        }
        return ability;
    }
}
