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
        if (objectPrefab == null)
        {
            return;
        }

        Debug.DrawRay(collision.GetContact(0).point, collision.GetContact(0).normal, Color.red, 100f);
        GameObject instance = Instantiate(objectPrefab, collision.GetContact(0).point, Quaternion.Euler(collision.GetContact(0).normal));
        Destroy(instance, objectLifeTime);
    }
}