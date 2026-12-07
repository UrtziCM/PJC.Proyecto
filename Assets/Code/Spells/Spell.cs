using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;



[CreateAssetMenu(fileName = "Spell", menuName = "Spells/Spell", order = -1)]
public class Spell : ScriptableObject
{
    [SerializeField]
    public int manaCost;
    [SerializeField]
    public float damage;
    [SerializeField]
    public float cooldown;
    [SerializeField]
    public float speed;
    public List<SpellCollisionEffect> CollisionEffects;
    public List<SpellEffect> CastEffects;

}
