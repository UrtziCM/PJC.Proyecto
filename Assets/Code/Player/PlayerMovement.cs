using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float baseMoveSpeed = 6f;
    [SerializeField] private float baseGravity = -20f;

    [Header("Force / Impact Settings")]
    [SerializeField] private float mass = 1f;
    [SerializeField] private float forceDamping = 5f;

    [Header("Stats Modifiers")]
    public float speedModifier = 0f;
    public float gravityModifier = 0f;

    private float moveSpeed
    {
        get { return baseMoveSpeed * Mathf.Max(0f, 1f + speedModifier); }
    }

    private float gravity
    {
        get { return baseGravity * Mathf.Max(0f, 1f + gravityModifier); }
    }

    [SerializeField]
    public GameObject head;
    Vector2 lookDelta;
    [SerializeField]
    private float sensitivity;
    Vector2 rotation = Vector2.zero;
    PlayerAnimation _anim;

    private CharacterController _controller;
    private Vector2 _moveInput;
    private Vector3 _verticalVelocity;
    private Vector3 _impactForce;

    public bool isDead;

    private Vector3 warpPosition;

    public void Die()
    {
        isDead = true;
    }

    public void Respawn(Vector3 position)
    {
        _controller.transform.position = position;
        isDead = false;
    }

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _anim = GetComponent<PlayerAnimation>();
    }

    private void Update()
    {
        if (isDead)
            return;

        HandleLook();
        HandleMovementAndGravity();
        ApplyExternalForces();
        _anim.SetSpeed(Vector2.right * _moveInput.x + Vector2.up * _moveInput.y);
    }

    void HandleLook()
    {
        rotation.y += lookDelta.x * sensitivity * Time.deltaTime;
        rotation.x -= lookDelta.y * sensitivity * Time.deltaTime;

        rotation.x = Mathf.Clamp(rotation.x, -90, 89.9f);
        head.transform.localRotation = Quaternion.Euler(rotation.x, 0, 0);
        transform.rotation = Quaternion.Euler(0, rotation.y, 0);
    }

    public void OnMove(InputValue value)
    {
        _moveInput = value.Get<Vector2>();
    }

    public void OnLook(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        lookDelta = input;
    }
    
    private void HandleMovementAndGravity()
    {
        if (_controller.isGrounded && _verticalVelocity.y < 0)
        {
            _verticalVelocity.y = -2f;
        }
        Vector3 move = transform.right * _moveInput.x + transform.forward * _moveInput.y;
        _verticalVelocity.y += gravity * Time.deltaTime;

        Vector3 finalVelocity = (move * moveSpeed) + _verticalVelocity + _impactForce;
        _controller.Move(finalVelocity * Time.deltaTime);

        if (warpPosition != Vector3.zero)
        {
            _controller.enabled = false; // por qué unity, por qué
            transform.position = warpPosition;
            _impactForce = Vector3.zero;
            _verticalVelocity = Vector3.zero;
            warpPosition = Vector3.zero;
            _controller.enabled = true;
        }

    }

    private void ApplyExternalForces()
    {
        if (_impactForce.magnitude > 0.2f)
        {
            _impactForce = Vector3.Lerp(_impactForce, Vector3.zero, forceDamping * Time.deltaTime);
        }
        else
        {
            _impactForce = Vector3.zero;
        }
    }

    public void AddForce(Vector3 direction, float magnitude)
    {
        direction.Normalize();

        if (direction.y < 0)
        {
            direction.y = -direction.y;
        }
        if (direction.y > 0)
        {
            _verticalVelocity.y += (direction.y * magnitude) / mass;
            direction.y = 0;
        }
        _impactForce += (direction * magnitude) / mass;
    }

    public void Warp(Vector3 position)
    {
        Debug.Log("Warping character to " + position);
        warpPosition = position;
    }
}
