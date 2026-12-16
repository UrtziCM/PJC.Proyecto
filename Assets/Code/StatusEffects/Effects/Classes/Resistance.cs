using UnityEngine;


[CreateAssetMenu(fileName = "Resistance", menuName = "StatusEffects/Effects/Resistance")]
public class Resistance : Effect
{
    [SerializeField]private float value = -0.9f;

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

        HealthComponent movement = target.GetComponent<HealthComponent>();
        

        if (movement != null) 
        {
            movement.takeDmgModifier += amount;
        }
    }
}