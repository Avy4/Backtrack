using UnityEngine;
using UnityEngine.InputSystem;

public class GroundChecker : MonoBehaviour
{

    #region Physics Variables
    public float moveSpeed = 7f;
    public float jumpForce = 6f;
    #endregion
    
    private Vector3 initialPosition;

    #region Actions
    private InputActionMap actionMap;
    private InputAction moveAction;
    private InputAction jumpAction;
    private Vector2 movementInput = Vector2.zero;
    private bool triedToJump = false;
    #endregion
    
    #region GroundCheck
    [SerializeField] LayerMask groundLayer;
    [SerializeField] LayerMask phantomLayer;
    private float radius = .4f;

    // For the Miku Playermodel apparently maxDistance = 1f, anchorModifier = Vector3(0, 0, 0) works
    private float maxDistance = .2f;
    private Vector3 anchorModifier = new Vector3(0, .5f, 0); 
    public bool isGrounded {get; private set;}= true;
    #endregion

    void Start()
    {

    }

    void FixedUpdate()
    {
        GroundCheck();
    }

    void GroundCheck()
    {
        // Raycasts a Sphere down from position - anchorModifier. If it hits the groundLayer or the phantomLayer you are grounded.
        isGrounded = Physics.SphereCast(transform.position - anchorModifier, radius, Vector3.down, out _, maxDistance, groundLayer | phantomLayer);
    }
    public bool IsGrounded => isGrounded;
}

