using UnityEngine;


[CreateAssetMenu(fileName = "Poison", menuName = "StatusEffects/Effects/Poison")]
public class Poison : Effect
{
    [SerializeField] private float damagePerTick = 0.05f;
    [SerializeField] private float tickInterval = 0.5f;

    public override void OnTick(StatusEffect info, GameObject target, float deltaTime, float elapsedTime)
    {
        if (target.TryGetComponent(out HealthComponent health))
        {
            //Tiempo que llevava envenenado en el frame anterior
            float previousTime = elapsedTime - deltaTime;

            //Cantidad de golpes en el frame anterior
            int hitsUntilBefore = (int)(previousTime / tickInterval);
            //CAntidad de golpes en este frame
            int hitsUntilNow = (int)(elapsedTime / tickInterval);

            //Si la cantidad de golpes este frame es mayo a la anterior -> recivo daño
            if (hitsUntilNow > hitsUntilBefore)
            {
                health.TakeDamage(damagePerTick);
            }
        }
    }
}