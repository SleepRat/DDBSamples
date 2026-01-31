using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PassiveAbility
{
    protected Entity host;
    public UIPassiveAbility UI;
    public string Name;
    public string Description;
    public PassiveAbility(PassiveAbilitySO data, Entity host)
    {
        this.host = host;
        this.Name = data.Name;
        this.Description = data.Description;
    }
    public abstract void Activate();
    public abstract void Deactivate();
}
