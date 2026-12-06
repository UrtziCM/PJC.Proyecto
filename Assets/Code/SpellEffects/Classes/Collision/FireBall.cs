using UnityEditorInternal.Profiling.Memory.Experimental.FileFormat;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.EventSystems.EventTrigger;
[CreateAssetMenu(
    fileName = "FireBall",
    menuName = "Spells/CollisionEffect/DmgExplosion"
)]
public class FireBall : SpellCollisionEffect
{
    [SerializeField] private float radius = 5f;
    [SerializeField] private float maxDmg = 1f;
    [SerializeField] private float minDmg = 0.1f;
    [SerializeField] private LayerMask entities;

    private Vector3 center = Vector3.zero;

    public override void Execute(Spell info, Collision collision)
    {
        Debug.Log("Example collision effect at " + collision.transform.position);

        center = collision.transform.position;

        Collider[] colliders = Physics.OverlapSphere(center, radius, entities);

        foreach (Collider col in colliders)
        {
            HealthComponent objectHP = col.GetComponentInParent<HealthComponent>();

            if (objectHP == null) continue;

            float distance = Vector3.Distance(center, col.ClosestPoint(center));

            float dmgModifier = Mathf.InverseLerp(0f, radius, distance);

            float dmg = Mathf.Lerp(maxDmg, minDmg, dmgModifier);

            objectHP.TakeDamage(dmg);
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(center, radius);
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