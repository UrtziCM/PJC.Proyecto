using UnityEngine;
using UnityEngine.Events;



[CreateAssetMenu(fileName = "Spell", menuName = "Spell")]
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
    public UnityEvent<Collision, Spell> OnCollision;
    public UnityEvent<Spell> OnCast;

}
