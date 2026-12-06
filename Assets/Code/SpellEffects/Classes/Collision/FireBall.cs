using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.EventSystems.EventTrigger;
[CreateAssetMenu(
    fileName = "FireBall",
    menuName = "Spells/CollisionEffect/DmgExplosion"
)]
public class FireBall : SpellCollisionEffect
{
    [SerializeField] private float radius = 5f;
    [SerializeField] private float maxDmg = 1f;
    [SerializeField] private float minDmg = 0.1f;
    [SerializeField] private LayerMask entities;

    public override void Execute(Spell info, Collision collision)
    {
        Debug.Log("Example collision effect at " + collision.transform.position);

        Collider[] colliders = Physics.OverlapSphere(collision.transform.position, radius, entities);

        foreach (Collider entitie in colliders)
        {
            
        }
    }
}