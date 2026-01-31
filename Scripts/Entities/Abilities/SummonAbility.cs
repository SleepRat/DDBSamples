using UnityEngine;

public class SummonAbility : ToggleAbility
{
    PlayerEntity player;
    Entity Summon;
    Entity ActiveSummon;

    public SummonAbility(SummonAbilitySO data, Entity host) : base(data, host)
    {
        Summon = data.Summon;
        if (host is PlayerEntity player) this.player = player;
    }
    public override void Cast(Vector2 targetPos, out Entity target)
    {
        target = null;
        if (CollisionCheck.EntityWall(targetPos)) return;
        Transform entityTransform = isPlayer? GameManager.Instance.AlliesTransform : GameManager.Instance.EnemiesTransform;
        if (!displayingArea)
        {
            if (!isPlayer)
            {
                host.Abilities.DisplayAttackArea(targetPos, displayType, entityTransform, false);
                host.Abilities.CastTelegraph(Visual, true, targetPos, entityTransform, trackTarget, out AbilityVisual _);
            }
            else host.Abilities.DisplayAttackArea(targetPos, displayType);
            displayingArea = true;
            host.Abilities.displayingAbility = true;
            return;
        }
        CreateSummon(Summon, targetPos, isPlayer);
        Toggle();
        host.Abilities.ClearAttackArea();
        displayingArea = false;
    }
    public override void Toggle()
    {
        if (toggledOn) Deactivate();
        else
        {
            host.Stats.AddManaStrain(cost);
            SoundManager.Instance.PlaySound(SoundName, SoundType, 1f, true);
            toggledOn = true;
            if (UI != null) UI.ToggleActive();
        }
    }
    protected override void Deactivate()
    {
        if (ActiveSummon == null)
        {
            GameManager.Instance.OnNextLevel -= Deactivate;
            if (!host.dead) host.Stats.OnCoreStatChange -= AdjustStats;
            return;
        }
        DestroySummon();
        toggledOn = false;
        cooldown = currentCoolDown;
        if (UI != null) UI.ToggleActive();
        if(!host.dead)
        {
            host.Stats.OnCoreStatChange -= AdjustStats;
            host.Stats.RemoveManaStrain(cost);
        }
        GameManager.Instance.OnNextLevel -= Deactivate;
    }
    public virtual void CreateSummon(Entity summon, Vector2 pos, bool ally)
    {
        ActiveSummon = host.Abilities.CastSummon(summon, pos, ally);
        ActiveSummon.Renderer.Summon();
        ActiveSummon.CreatureType = ally? CreatureType.Ally : CreatureType.Enemy;
        ActiveSummon.summoned = true;
        ActiveSummon.master = host;
        host.summonCount++;
        host.Stats.OnCoreStatChange += AdjustStats;
        NPCStatus stats = (NPCStatus)ActiveSummon.Stats;
        stats.SummonStatScale((int)(host.Stats.focus * .5f));
        ActiveSummon.Initialize();
        if (isPlayer && !player.combatMode) ActiveSummon.Navigator.following = true;
        ActiveSummon.OnDeath += Deactivate;
        GameManager.Instance.OnNextLevel += Deactivate;
    }
    public virtual void DestroySummon()
    {
        if (host.dead) { ActiveSummon.OnDeath -= Deactivate; return; }
        host.summonCount--;
        ActiveSummon.OnDeath -= Deactivate;
        host.Abilities.RemoveSummon(ActiveSummon);
        Entity kill = ActiveSummon;
        ActiveSummon = null;
        if (!kill.dead) kill.Die();
    }
    public virtual void AdjustStats(StatType type)
    {
        if (type != StatType.Focus) return;
        NPCStatus stats = (NPCStatus)ActiveSummon.Stats;
        stats.SummonStatScale((int)(host.Stats.focus * .5f));
    }
}
