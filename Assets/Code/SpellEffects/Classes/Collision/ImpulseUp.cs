using UnityEngine;
[CreateAssetMenu(
    fileName = "ImpulseUp", // Cambiar example por el nombre de hechizo
    menuName = "Spells/CollisionEffect/ImpulseUp" // Cambiar example por el nombre de hechizo
)]
public class ImpulseUp : SpellCollisionEffect
{
    [SerializeField]
    private float impulseForce;
    [SerializeField]
    private float radius;
    [SerializeField]
    private LayerMask affected;
    public override void Execute(Spell info, Collision collision)
    {
        Vector3 explosionPoint = collision.contacts[0].point;

        foreach (Collider col in Physics.OverlapSphere(explosionPoint, radius, affected))
        {
            if (col.TryGetComponent(out Rigidbody rb))
            {
                if (rb.isKinematic) return;
                rb.AddForce(Vector3.up * impulseForce, ForceMode.Impulse);
            }
            if (col.TryGetComponent(out PlayerMovement pm))
            {
                pm.AddForce(Vector3.up, impulseForce);
            }
        }

    }
}
