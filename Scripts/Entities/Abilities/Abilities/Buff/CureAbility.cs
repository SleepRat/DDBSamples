using System.Collections.Generic;

public class CureAbility : BuffAbility
{
    PlayerEntity player;
    List<StatusEffect> remove = new List<StatusEffect>();
    public CureAbility(BuffAbilitySO data, Entity host) : base(data, host) { player = (PlayerEntity)host; }

    public override void Decrement() { } public override void Expire() { } public override bool Prerequisites(Entity target) { return true; }
    public override void Cast()
    {
        remove.Clear();
        if (host.Stats.activeEffects.Count == 0) return;
        else
        {
            foreach (KeyValuePair<StatusEffect, UIStatusEffect> effect in host.StatusEffects.activeEffects)
            {
                if (effect.Value.positive) continue;
                remove.Add(effect.Key);
            }
            if (remove.Count == 0) return;
        }
        base.Cast();
        SoundManager.Instance.PlaySound("Cure", SoundType.Magic, 1f, true);
        foreach (StatusEffect effect in remove)
            host.Stats.RemoveStatusEffect(effect);
        host.Abilities.CastSpell(Visual, host.position, host.TelegraphTransform, trackTarget, out AbilityVisual _);
    }
}
