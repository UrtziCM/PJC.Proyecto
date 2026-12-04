using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "Spell", menuName = "Spell")]
public class Spell : ScriptableObject
{
    [SerializeField]
    private int manaCost;
    [SerializeField]
    private float damage;
    [SerializeField]
    private float cooldown;
    [SerializeField]
    private float speed;
    public UnityEvent OnCollision;
    public UnityEvent OnCast;

}
