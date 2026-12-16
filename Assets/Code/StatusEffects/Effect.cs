using UnityEngine;

public abstract class Effect : ScriptableObject
{
    public virtual void OnApply(StatusEffect info, GameObject target) { }
    public virtual void OnTick(StatusEffect info, GameObject target, float deltaTime) { }
    public virtual void OnRemove(StatusEffect info, GameObject target) { }

}
