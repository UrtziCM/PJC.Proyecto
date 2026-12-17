using UnityEngine;

[CreateAssetMenu(fileName = "Gravity", menuName = "Spells/CollisionEffect/Gravity")]
public class Gravity : ExampleEffectCollision
{
    [SerializeField] GameObject gravityArea;

    Vector3 center;
    //Hacer una area On trigger state
    //Dentro de un prefab, Dentro del area, OnTrigger Stay Gravedad inversa
    public override void Execute(Spell info, Collision collision)
    {
        center = collision.contacts[0].point;
        GameObject sA = Instantiate(gravityArea, center, Quaternion.identity);
        sA.GetComponent<GravityArea>().SetGravityAreaInstance(sA);

        Debug.DrawRay(center, Vector2.up, Color.red);
    }
}
