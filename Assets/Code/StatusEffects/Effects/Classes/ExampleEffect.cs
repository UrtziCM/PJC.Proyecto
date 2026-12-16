using UnityEngine;


[CreateAssetMenu(fileName = "Example", menuName = "StatusEffects/Effects/Example")]
public class StatusStatsModification : Effect
{
    [SerializeField]private float value = -0.5f;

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

        /* PlayerMovement movement = target.GetComponent<PlayerMovement>();
        

        if (movement != null) 
        {
            movement.speedModifier += amount;
        }*/
    }
}