using UnityEngine;

[CreateAssetMenu(fileName = "SpellEffect", menuName = "Spell/CollisionEffect")]
public abstract class SpellCollisionEffect : ScriptableObject
{
    public abstract void Execute(Spell info, Collision collision);
}
