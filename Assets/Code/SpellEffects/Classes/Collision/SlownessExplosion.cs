using System.Collections;
using UnityEngine;
[CreateAssetMenu(
    fileName = "SlownessExplosion",
    menuName = "Spells/CollisionEffect/SlownessExplosion"
)]
public class SlownessExplosion : SpellCollisionEffect
{
    [SerializeField] private float radius = 3f;
    [SerializeField] private float slownessEffect = 0.5f;
    [SerializeField] private float slownessTime = 4f;
    [SerializeField] private LayerMask entities;

    public override void Execute(Spell info, Collision collision)
    {
        Vector3 center = collision.contacts[0].point;
        Collider[] colliders = Physics.OverlapSphere(center, radius, entities);
        foreach (Collider col in colliders)
        {
            if (col.TryGetComponent(out PlayerMovement movementComponent))
            {
                float time = 0f;
                while (time < slownessTime)
                {
                    //movementComponent.speed = movementComponent.speed * slownessEffect;
                    time += Time.deltaTime;
                }
            }
        }
        Debug.DrawRay(center, Vector3.up, Color.purple, 100f);
    }
}

