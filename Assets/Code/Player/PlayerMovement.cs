using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput), typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    public GameObject head;
    Rigidbody rb;
    Vector3 direction;
    Vector2 lookDelta;
    [SerializeField]
    public float speed;
    float maxSpeed;
    [SerializeField]
    private float runningMultiplier;
    bool running = false;

    [SerializeField]
    private float sensitivity;

    PlayerAnimation anim;

    Vector2 rotation = Vector2.zero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<PlayerAnimation>();
        maxSpeed = speed * runningMultiplier;

        anim.SetRagdoll(false);
    }

    public void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        direction = new Vector3(input.x, 0, input.y);
    }

    public void OnLook(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        lookDelta = input;
    }

    // Update is called once per frame
    void Update()
    {
        rotation.y += lookDelta.x * sensitivity * Time.deltaTime;
        rotation.x -= lookDelta.y * sensitivity * Time.deltaTime;

        rotation.x = Mathf.Clamp(rotation.x, -90, 90);
        head.transform.localRotation = Quaternion.Euler(rotation.x, 0, 0);
        transform.rotation = Quaternion.Euler(0, rotation.y, 0);
    }

    private void FixedUpdate()
    {
        var speedCurrent = rb.linearVelocity.magnitude;
        Vector3 flatForward = new Vector3(head.transform.forward.x, 0, head.transform.forward.z);
        rb.linearVelocity = (Quaternion.LookRotation(flatForward) * direction * (!running ? speed : maxSpeed)) + (9.8f * rb.mass * Vector3.down);
        anim.SetSpeed(Vector2.right * direction.x + Vector2.up * direction.z);
    }
}
