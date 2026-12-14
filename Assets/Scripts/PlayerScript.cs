using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;
using Unity.VisualScripting;

public class PlayerScript : MonoBehaviour
{
    private Rigidbody2D rigidbody2D;
    private float xMovement;
    private bool playerFacingRight = true;
    private bool playerIsWalking = false;

    [Header("Player Action Variables")]
    [SerializeField] private float movementSpeed = 1f;
    [SerializeField] [Range(0,1)] private float walkSpeedModifier = 0.5f;
    [SerializeField] private float jumpForce = 100f;
    [SerializeField] private float maxJumpActivationDistance = 0.1f;
    [SerializeField] private float dodgeDistance = 1f;
    [SerializeField] private float dodgeDuration = 0.5f;
    [SerializeField] private float attackRadius = 1f;
    [SerializeField] private Transform attackPoint;

    [Header("Layer Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask enemyLayers;

    void Awake()
    {
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
    {
        PlayerMovement();
    }
    [ExecuteAlways]
    void Update()
    {
        Debug.DrawRay(
        transform.position,
        Vector2.down * maxJumpActivationDistance,
        Color.red
        );
    }

    #region Input System Callbacks
    public void OnJump(InputAction.CallbackContext context)
    {
        Debug.Log("Jump");
        bool onFloor = false;
        RaycastHit2D hit = Physics2D.Raycast(transform.position,Vector2.down,maxJumpActivationDistance,groundLayer);
        Debug.Log(hit);
        if (hit) onFloor = true;
        if (context.started && onFloor)
        {
            Debug.Log("Actually Jumped");
            rigidbody2D.linearVelocity = Vector2.zero;
            rigidbody2D.AddForce(new Vector2(0,jumpForce),ForceMode2D.Impulse);
        }
    }
    public void OnMovement(InputAction.CallbackContext context)
    {
        xMovement = context.ReadValue<float>();
        if(xMovement<0) playerFacingRight = false;
        else if(xMovement>0) playerFacingRight = true;
    }
    public void OnDodge(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if(xMovement == 0f)
            {
                if(playerFacingRight) rigidbody2D.DOMoveX(transform.position.x-dodgeDistance,dodgeDuration);
                else rigidbody2D.DOMoveX(transform.position.x+dodgeDistance,dodgeDuration);
            }
            else if(playerFacingRight) rigidbody2D.DOMoveX(transform.position.x+dodgeDistance,dodgeDuration);
            else rigidbody2D.DOMoveX(transform.position.x-dodgeDistance,dodgeDuration);
        }
    }
    public void OnWalk(InputAction.CallbackContext context)
    {
        if (context.started) playerIsWalking = true;
        else if (context.canceled) playerIsWalking = false;
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        Debug.Log("Attack");
        if (context.started)
        {
            Debug.Log("Actually Attack");
            Collider2D[] enemyColliders = Physics2D.OverlapCircleAll(attackPoint.position,attackRadius,enemyLayers);
            if(enemyColliders.Length > 0)
            {
                Debug.Log("We hit enemy!!");
            }
        }
    }
    #endregion

    public void PlayerMovement()
    {
        if(!playerIsWalking) rigidbody2D.linearVelocityX = xMovement*movementSpeed;
        else rigidbody2D.linearVelocityX = xMovement*movementSpeed*walkSpeedModifier;
    }
    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(attackPoint.position,attackRadius);
    }
}
