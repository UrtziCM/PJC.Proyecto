using UnityEngine;
[CreateAssetMenu(
    fileName = "DirectHitDamage", // Cambiar example por el nombre de hechizo
    menuName = "Spells/CollisionEffect/DirectHitDamage" // Cambiar example por el nombre de hechizo
)]
public class DirectHitDamage : SpellCollisionEffect
{
    public override void Execute(Spell info, Collision collision)
    {
        Debug.Log("Hit");
        if (collision.collider.TryGetComponent(out HealthComponent hp))
        {
            Debug.Log("Hit and hp got");
            hp.TakeDamage(info.damage);
        }
    }
}
