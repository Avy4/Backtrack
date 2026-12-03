
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GroundChecker playerMovement;

    [Header("Animation Settings")]
    [SerializeField] private float animationDampTime = 0.1f;

    [Header("Prone")]
    [SerializeField] private bool toggleProne = true;

    // Animator parameter hashes
    private readonly int speedHash = Animator.StringToHash("Speed");
    private readonly int groundedHash = Animator.StringToHash("IsGrounded");
    private readonly int verticalVelocityHash = Animator.StringToHash("VerticalVelocity");

    void Start()
    {
        // Find the Player action map
        var defaultActions = InputSystem.actions;
        defaultActions.FindActionMap("Player");
    }

    void Update()
    {
        UpdateMovementAnimation();
        UpdateAirAnimation();
    }

    void UpdateMovementAnimation()
    {
        Vector3 horizontalVelocity = new Vector3(
            rb.linearVelocity.x,
            0f,
            rb.linearVelocity.z
        );

        float speed = horizontalVelocity.magnitude;
        animator.SetFloat(speedHash, speed, animationDampTime, Time.deltaTime);
    }

    void UpdateAirAnimation()
    {
        bool grounded = true;
        if (playerMovement != null)
            grounded = playerMovement.IsGrounded;

        float verticalVelocity = rb.linearVelocity.y;

        animator.SetBool(groundedHash, grounded);
        animator.SetFloat(verticalVelocityHash, verticalVelocity);
    }
}