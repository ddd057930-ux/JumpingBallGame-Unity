using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    [Header("Movement & Jump")]
    public float moveSpeed = 8f;
    public float jumpForce = 6.5f;
    [System.NonSerialized] public float airControlMultiplier = 0.65f;
    [System.NonSerialized] public float groundRayDistance = 0.65f;

    [Header("Platformer Feel (Lab 3: Coyote Time & Jump Buffer)")]
    [System.NonSerialized] public float coyoteTimeDuration = 0.15f;
    [System.NonSerialized] public float jumpBufferDuration = 0.15f;

    private Rigidbody rb;
    private PlayerStats stats;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private float horizontalInput;
    private float verticalInput;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        stats = GetComponent<PlayerStats>();
    }

    private void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundRayDistance);

        // Coyote Time
        if (isGrounded)
            coyoteTimer = coyoteTimeDuration;
        else
            coyoteTimer -= Time.deltaTime;

        // Jump Buffering
        if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.Space))
            jumpBufferTimer = jumpBufferDuration;
        else
            jumpBufferTimer -= Time.deltaTime;

        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            PerformJump();
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
        }
    }

    private void FixedUpdate()
    {
        float speed = stats != null ? stats.TotalSpeed : moveSpeed;
        float control = isGrounded ? 1f : airControlMultiplier;

        Vector3 camForward = Vector3.forward;
        Vector3 camRight = Vector3.right;

        if (Camera.main != null)
        {
            camForward = Camera.main.transform.forward;
            camForward.y = 0f;
            camForward.Normalize();

            camRight = Camera.main.transform.right;
            camRight.y = 0f;
            camRight.Normalize();
        }

        Vector3 direction = (camRight * horizontalInput + camForward * verticalInput);
        if (direction.sqrMagnitude > 1f)
            direction.Normalize();

        rb.AddForce(direction * (speed * control), ForceMode.Acceleration);
    }

    private void PerformJump()
    {
        float jForce = stats != null ? stats.TotalJumpForce : jumpForce;
#if UNITY_6000_0_OR_NEWER
        Vector3 vel = rb.linearVelocity;
        if (vel.y < 0f) vel.y = 0f;
        rb.linearVelocity = vel;
#else
        Vector3 vel = rb.velocity;
        if (vel.y < 0f) vel.y = 0f;
        rb.velocity = vel;
#endif
        rb.AddForce(Vector3.up * jForce, ForceMode.Impulse);
    }
}
