using UnityEngine;
[CreateAssetMenu(
    fileName = "DirectHitDamage", // Cambiar example por el nombre de hechizo
    menuName = "Spells/CollisionEffect/DirectHitDamage" // Cambiar example por el nombre de hechizo
)]
public class DirectHitDamage : SpellCollisionEffect
{
    public override void Execute(Spell info, Collision collision)
    {
        if (collision.collider.TryGetComponent(out PlayerHealth hp))
        {
            hp.TakeDamage(info.damage);
        }
    }
}
