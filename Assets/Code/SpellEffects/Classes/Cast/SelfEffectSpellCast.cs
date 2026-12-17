using UnityEngine;
[CreateAssetMenu(
    fileName ="SelfEffect", // Cambiar example por el nombre de hechizo
    menuName = "Spells/CastEffect/SelfEffect" // Cambiar example por el nombre de hechizo
)]
public class SelfEffectSpellCast : SpellEffect
{
    [SerializeField] StatusEffect status;

    public override void Execute(Spell info, GameObject caster)
    {
        if (caster == null || status == null)
        {
            return;
        }

        if (caster.TryGetComponent(out StatusEffectManager manager))
        {
            manager.Apply(status);
        }
    }
}
