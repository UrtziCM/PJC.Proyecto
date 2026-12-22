using UnityEngine;

public class voidTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        other.GetComponent<HealthComponent>().TakeDamage(69);
    }
}
