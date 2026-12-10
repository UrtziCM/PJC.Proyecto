using UnityEngine;
[CreateAssetMenu(
    fileName ="Example", // Cambiar example por el nombre de hechizo
    menuName = "Spells/CastEffect/Example" // Cambiar example por el nombre de hechizo
)]
public class ExampleSpellCast : SpellEffect
{
    public override void Execute(Spell info, GameObject caster)
    {
        Debug.Log("Example cast effect");
    }
}
