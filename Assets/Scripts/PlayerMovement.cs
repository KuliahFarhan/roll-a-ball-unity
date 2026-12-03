using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider), typeof(PlayerInput))]
public sealed class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float acceleration = 13f;
    [SerializeField] private float maxSpeed = 6f;
    [SerializeField] private float sprintAcceleration = 22f;
    [SerializeField] private float sprintSpeed = 9.5f;
    [SerializeField] private float jumpSpeed = 6.65f;
    [SerializeField] private LayerMask jumpSurfaceLayers;

    private Rigidbody body;
    private SphereCollider sphere;
    private InputAction move;
    private InputAction sprint;
    private InputAction jump;
    private bool jumpQueued;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        sphere = GetComponent<SphereCollider>();
    }

    private void Start()
    {
        var actions = GetComponent<PlayerInput>().actions;
        move = actions.FindAction("Player/Move", true);
        sprint = actions.FindAction("Player/Sprint", true);
        jump = actions.FindAction("Player/Jump", true);
        jump.performed += QueueJump;
    }

    private void OnDestroy()
    {
        if (jump != null)
            jump.performed -= QueueJump;
    }

    private void QueueJump(InputAction.CallbackContext context)
    {
        if (isActiveAndEnabled)
            jumpQueued = true;
    }

    private void FixedUpdate()
    {
        Vector2 input = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
        bool sprinting = sprint.IsPressed();
        float speedLimit = sprinting ? sprintSpeed : maxSpeed;
        float driveAcceleration = sprinting ? sprintAcceleration : acceleration;

        Vector3 velocity = body.linearVelocity;
        Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
        Vector3 drive = new Vector3(input.x, 0f, input.y) * driveAcceleration;
        horizontal = Vector3.ClampMagnitude(horizontal + drive * Time.fixedDeltaTime, speedLimit);

        if (jumpQueued && CanJump(velocity))
            velocity.y = jumpSpeed;

        jumpQueued = false;
        body.linearVelocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
    }

    private bool CanJump(Vector3 velocity)
    {
        Bounds bounds = sphere.bounds;
        float radius = bounds.extents.y;
        float probeRadius = radius * .85f;
        float probeDistance = radius - probeRadius + .12f;
        if (!Physics.SphereCast(bounds.center, probeRadius, Vector3.down, out RaycastHit hit,
                probeDistance, jumpSurfaceLayers, QueryTriggerInteraction.Ignore))
            return false;

        return hit.normal.y >= .6f && Vector3.Dot(velocity, hit.normal) <= .6f;
    }

    public void Stop()
    {
        enabled = false;
        jumpQueued = false;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.isKinematic = true;
    }
}
