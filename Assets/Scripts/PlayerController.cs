using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Déplacement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Saut")]
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private float groundCheckRadius = 0.3f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Références")]
    [SerializeField] private Transform cameraTransform;

    private Rigidbody rb;
    private Vector2 moveInput;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        forward = forward.normalized;

        Vector3 right = cameraTransform.right;
        right.y = 0f;
        right = right.normalized;

        Vector3 direction = forward * moveInput.y + right * moveInput.x;

        rb.linearVelocity = new Vector3(
            direction.x * moveSpeed,
            rb.linearVelocity.y,
            direction.z * moveSpeed);

        if (forward.sqrMagnitude > 0.01f)
        {
            Quaternion rotationVisee = Quaternion.LookRotation(forward);
            Quaternion rotation = Quaternion.Slerp(
                rb.rotation,
                rotationVisee,
                rotationSpeed * Time.fixedDeltaTime);

            rb.MoveRotation(rotation);
        }
    }

    private Vector3 GroundCheckPosition =>
        transform.position + Vector3.up * 0.1f;

    private bool IsGrounded()
    {
        return Physics.CheckSphere(
            GroundCheckPosition,
            groundCheckRadius,
            groundLayer);
    }

    private void OnJump()
    {
        if (IsGrounded() && rb.linearVelocity.y <= 0.1f)
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                0f,
                rb.linearVelocity.z);

            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(GroundCheckPosition, groundCheckRadius);
    }
}
