using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class LightAbility : ToggleAbility
{
    LightSource light;
    AbilityVisual visual;
    public LightAbility(ToggleAbilitySO data, Entity host) : base(data, host)
    {
        PlayerEntity player = host as PlayerEntity;
        light = player.FOV.playerLight;
    }
    public override void Cast()
    {
        Toggle();
    }
    public override void Toggle()
    {
        if (!toggledOn)
        {
            if (!host.Stats.AddManaStrain(cost)) return;
            Perform();
            toggledOn = true;
            SoundManager.Instance.PlaySound("Shield", SoundType.Magic, 1f, true);
            host.Abilities.CastTelegraph(Visual, true, host.position, host.TelegraphTransform, true, out AbilityVisual created);
            visual = created;
            if (UI != null) UI.ToggleActive();
            host.OnDeath += Deactivate;
            GameManager.Instance.OnNextLevel += Deactivate;
        }
        else Deactivate();
    }
    public override void Perform()
    {
        light.radius += 1;
        light.intensity += 2;
        CameraManager.Instance.ZoomOutPerm(1);
        host.GetVision();
    }
    protected override void Deactivate()
    {
        GameManager.Instance.OnNextLevel -= Deactivate;
        light.radius -= 1;
        light.intensity -= 2;
        CameraManager.Instance.ZoomInPerm(1);
        host.GetVision();
        if (UI != null) UI.ToggleActive();
        host.Stats.RemoveManaStrain(cost);
        SoundManager.Instance.PlaySound("Deactivate", SoundType.Magic, 1f, true);
        host.OnDeath -= Deactivate;
        visual.Expire();
        toggledOn = false;
    }
}
