using System;
using System.Collections;
using UnityEngine;

public class GravityArea : MonoBehaviour
{
    [SerializeField] float radius = 5f;
    [SerializeField] float gravityDuration = 5f;
    GameObject gravityAreaInstance;
    private void Start()
    {
        this.transform.localScale = new Vector3(radius, radius, radius);
        StartCoroutine(TimeToLive());
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out Rigidbody rb))
        {
            rb.AddForce(Vector3.up * 10 * Time.fixedDeltaTime, ForceMode.Force);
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
