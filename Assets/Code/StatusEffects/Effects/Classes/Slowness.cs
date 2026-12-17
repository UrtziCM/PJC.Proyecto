using UnityEngine;

[CreateAssetMenu(fileName = "Slowness", menuName = "StatusEffects/Effects/Slowness")]
public class Slowness : Effect
{
    public float value = -0.5f;

    public override void OnApply(StatusEffect info, GameObject target)
    {
        ChangeModifier(target, value);
    }

    public override void OnRemove(StatusEffect info, GameObject target)
    {
        ChangeModifier(target, -value);
    }

    private void ChangeModifier(GameObject target, float amount)
    {
        PlayerMovement movement = target.GetComponent<PlayerMovement>();

        if (movement != null)
        {
            movement.speedModifier += amount;
        }

    }
}
