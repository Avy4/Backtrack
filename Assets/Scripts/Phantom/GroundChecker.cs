using UnityEngine;
using UnityEngine.InputSystem;
public class GroundChecker : MonoBehaviour
{  
    #region GroundCheck
    [SerializeField] LayerMask groundLayer;
    [SerializeField] LayerMask phantomLayer;
    private float radius = .4f;
    private float maxDistance = .2f;
    private Vector3 anchorModifier = new Vector3(0, .5f, 0); 
    public bool isGrounded {get; private set;} = true;
    #endregion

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