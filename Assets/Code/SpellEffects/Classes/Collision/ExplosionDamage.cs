using UnityEngine;
[CreateAssetMenu(
    fileName = "ExplosionDamage",
    menuName = "Spells/CollisionEffect/ExplosionDamage"
)]
public class ExplosionDamage : SpellCollisionEffect
{
    [SerializeField] private float radius = 5f;
    [SerializeField] private float maxDmg = 1f;
    [SerializeField] private float minDmg = 0.1f;
    [SerializeField] private LayerMask entities;

    private Vector3 center = Vector3.zero;

    public override void Execute(Spell info, Collision collision)
    {
        center = collision.contacts[0].point; 
        Collider[] colliders = Physics.OverlapSphere(center, radius, entities);
        foreach (Collider col in colliders)
        {
            //HealthComponent objectHP = col.GetComponentInParent<HealthComponent>();
            //if (objectHP == null) continue;
            if (col.TryGetComponent(out HealthComponent objectHP))
            {
                float distance = Vector3.Distance(center, col.ClosestPoint(center));
                float dmgModifier = Mathf.InverseLerp(0f, radius, distance);
                float dmg = Mathf.Lerp(maxDmg, minDmg, dmgModifier);
                objectHP.TakeDamage(dmg);
            }

        }
        Debug.DrawRay(center, Vector3.up, Color.red, 100f);
    }

    private void OnDrawGizmos()
    {
        if (center != Vector3.zero)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(center, radius);
        }
    }
}