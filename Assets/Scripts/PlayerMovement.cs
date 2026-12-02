using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
public sealed class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float acceleration = 13f;
    [SerializeField] private float maxSpeed = 6f;

    private Rigidbody body;
    private InputAction move;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        move = GetComponent<PlayerInput>().actions.FindAction("Player/Move", true);
    }

    private void FixedUpdate()
    {
        Vector2 input = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
        Vector3 velocity = body.linearVelocity;
        Vector3 horizontal = new Vector3(velocity.x, 0f, velocity.z);
        if (horizontal.sqrMagnitude > maxSpeed * maxSpeed)
        {
            horizontal = horizontal.normalized * maxSpeed;
            body.linearVelocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
        }

        body.AddForce(new Vector3(input.x, 0f, input.y) * acceleration, ForceMode.Acceleration);
    }

    public void Stop()
    {
        enabled = false;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.isKinematic = true;
    }
}
