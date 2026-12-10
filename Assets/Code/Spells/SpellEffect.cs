using UnityEngine;
public abstract class SpellEffect : ScriptableObject
{
    public abstract void Execute(Spell info, GameObject caster);
}
