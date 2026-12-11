using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    Animator animator;
    private List<Rigidbody> ragdollRbs = new();
    private List<Collider> ragdollColliders = new();

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        foreach (Rigidbody rb in GetComponentsInChildren<Rigidbody>())
        {
            if (rb.gameObject == gameObject)
                continue;
            ragdollRbs.Add(rb);
            rb.isKinematic = true;
            rb.useGravity = false;
            Collider collider = rb.GetComponent<Collider>();
            ragdollColliders.Add(collider);
            collider.enabled = false;

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CastBasic()
    {
        animator.SetTrigger("Cast Basic");
    }

    public void SetSpeed(Vector2 speed)
    {
        animator.SetFloat("Horizontal", speed.x);
        animator.SetFloat("Vertical", speed.y);

    }

    public void SetRagdoll(bool ragdoll)
    {
        if (ragdoll)
        {
            animator.enabled = false;
            ragdollRbs.ForEach((rb) =>
            {
                rb.isKinematic = false;
                rb.useGravity = true;
            });
            ragdollColliders.ForEach((collider) =>
            {
                collider.enabled = true;
            });
        }
        else
        {
            animator.enabled = true;
            ragdollRbs.ForEach((rb) =>
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            });
            ragdollColliders.ForEach((collider) =>
            {
                collider.enabled = false;
            });

        }
    }



}
