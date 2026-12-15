using System;
using System.Collections;
using UnityEngine;

public class GravityArea : MonoBehaviour
{
    [SerializeField] float radius = 10f;
    [SerializeField] float gravityDuration = 5f;
    [SerializeField] float antigravityForce = 100;
    GameObject gravityAreaInstance;
    private void Start()
    {
        this.GetComponent<SphereCollider>().radius = radius;
        StartCoroutine(TimeToLive());
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out CharacterController characterController))
        {
            characterController.Move(Vector3.up * antigravityForce * Time.deltaTime);
        }
    }
    IEnumerator TimeToLive()
    {
        float time = 0;
        while (time < gravityDuration)
        {
            time += Time.fixedDeltaTime;
            yield return null;
        }
        Destroy(gravityAreaInstance);
    }
    public void SetGravityAreaInstance(GameObject gravityInstance)
    {
        gravityAreaInstance = gravityInstance;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(this.transform.position, radius);
    }
}
