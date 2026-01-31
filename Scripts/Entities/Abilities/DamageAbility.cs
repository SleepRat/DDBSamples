using System.Collections.Generic;

public abstract class DamageAbility : ActiveAbility
{
    public int damageValue;
    public int attackValue;
    public AttackType attackType;
    public WeaponType weaponType;
    public List<ElementStatus> elements = new List<ElementStatus>();
    public DamageAbility(DamageAbilitySO data, Entity host) : base(data, host)
    {
        damageValue = data.damageValue;
        attackValue = data.attackValue;
        attackType = data.attackType;
        weaponType = data.weaponType;
        foreach(ElementStatus element in data.elementType)
            elements.Add(new ElementStatus(element.element, element.duration, element.baseChance));
    }
}
