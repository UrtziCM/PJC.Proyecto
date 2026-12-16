
using NUnit.Framework.Internal;
using System.Collections.Generic;
using UnityEngine;

public enum AcumulationMode
{
    Refresh,
    Acumulate,
    Ignore,

}
[CreateAssetMenu(fileName = "StatusEffect", menuName = "StatusEffects/Staus Effect", order = -1)]
public class StatusEffect : ScriptableObject
{
    public string effectName;
    public float duration = 3f;
    public AcumulationMode mode = AcumulationMode.Ignore;
    public List<Effect> effects;

    //Al aplicar las cosas
    public void Apply(GameObject target)
    {
        foreach (Effect effect in effects)
        {
            effect.OnApply(this, target);
        }
    }
    //Cada frame
    public void Tick(GameObject target, float deltaTime, float elapsedTime) 
    {
        foreach (Effect effect in effects)
        {
            effect.OnTick(this, target, deltaTime, elapsedTime);
        }
    }
    //Al terminar
    public void Remove(GameObject target) 
    {
        foreach (Effect effect in effects)
        {
            effect.OnRemove(this, target);
        }
    }

}
