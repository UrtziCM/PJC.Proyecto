using UnityEngine;
[CreateAssetMenu(fileName = "SpellEffect", menuName = "Spell/Effect")]
public abstract class SpellEffect : ScriptableObject
{
    public abstract void Execute(Spell info);
}
