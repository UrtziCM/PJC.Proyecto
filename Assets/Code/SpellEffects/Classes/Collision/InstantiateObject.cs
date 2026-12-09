using System.Collections;
using UnityEngine;
[CreateAssetMenu(
    fileName = "InstantiateObject",
    menuName = "Spells/CollisionEffect/InstantiateObject"
)]
public class InstantiateObject : SpellCollisionEffect
{
    [SerializeField] private GameObject objectPrefab;
    [SerializeField] private float objectLifeTime = 5f;

    public override void Execute(Spell info, Collision collision)
    {
        Debug.DrawRay(collision.transform.position, collision.GetContact(0).normal, Color.red);
    }
}