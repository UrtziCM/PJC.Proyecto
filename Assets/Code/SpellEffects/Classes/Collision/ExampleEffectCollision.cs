using UnityEngine;
[CreateAssetMenu(
    fileName = "ExampleCollision", // Cambiar example por el nombre de hechizo
    menuName = "Spells/CollisionEffect/Example" // Cambiar example por el nombre de hechizo
)]
public class ExampleEffectCollision : SpellCollisionEffect
{
    public override void Execute(Spell info, Collision collision)
    {
        Debug.Log("Example collision effect at " + collision.transform.position);
    }
}
