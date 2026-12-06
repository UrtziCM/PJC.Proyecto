using UnityEngine;

public abstract class SpellCollisionEffect : ScriptableObject
{
    public abstract void Execute(Spell info, Collision collision);
}
