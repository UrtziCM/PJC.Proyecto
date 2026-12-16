using UnityEngine;
[CreateAssetMenu(
    fileName = "SlownessExplosion",
    menuName = "Spells/CollisionEffect/SlownessExplosion"
)]
public class SlownessExplosion : SpellCollisionEffect
{
    [SerializeField] private float radius = 3f;
    [SerializeField] private StatusEffect status;
    [SerializeField] private LayerMask entities;

    public override void Execute(Spell info, Collision collision)
    {
        if (status == null)
        {
            return;
        }

        Vector3 center = collision.contacts[0].point;
        Collider[] colliders = Physics.OverlapSphere(center, radius, entities);

        foreach (Collider col in colliders)
        {
            if (col.TryGetComponent(out StatusEffectManager statusEffectManager))
            {
                StatusEffectManager manager = col.GetComponentInParent<StatusEffectManager>();

                if (manager != null)
                {
                    manager.Apply(status);
                }
            }
        }
        Debug.DrawRay(center, Vector3.up, Color.purple, 100f);
    }
}

