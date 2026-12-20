using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;
using Unity.VisualScripting;

public class PlayerScript : MonoBehaviour
{
    private readonly int Attack = Animator.StringToHash("Attack");
    private readonly int Block = Animator.StringToHash("Block");
    private Rigidbody2D rigidbody2D;
    private Animator animator;
    private float xMovement;
    private bool playerFacingRight = true;
    private bool playerIsWalking = false;
    private bool playerIsBlocking = false;

    [Header("Player Movement Settings")]
    [SerializeField] private float movementSpeed = 1f;
    [SerializeField] [Range(0,1)] private float walkSpeedModifier = 0.5f;

    [Header("Player Jump Settings")]
    [SerializeField] private float jumpForce = 100f;
    [SerializeField] private float maxJumpActivationDistance = 0.1f;

    [Header("Player Dodge Settings")]
    [SerializeField] private float dodgeDistance = 1f;
    [SerializeField] private float dodgeDuration = 0.5f;
    [SerializeField] private float dodgeCooldownTime = 0.2f;

    [Header("Player Attack Settings")]
    [SerializeField] private float attackRadius = 1f;
    [SerializeField] private float attackCooldownTime = 0.2f;
    [SerializeField] private float attackKnockbackDistance = 1f;
    [SerializeField] private float attackKnockbackDuration = 0.2f;
    [SerializeField] private Transform attackPoint;

    [Header("Player Block/Parry Settings")]
    [SerializeField] private float blockCooldownTime = 0.2f;
    [SerializeField] [Range(0f,1f)] private float blockWalkSpeedModifier = 0.5f;


    [Header("Layer Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask enemyLayers;

    
    private float attackTimer = 0f;
    private float dodgeTimer = 0f;
    private float blockTimer = 0f;
    private bool dodgeReady = true;
    private bool attackReady = true;
    private bool blockReady = true;

    void Awake()
    {
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        animator = gameObject.GetComponent<Animator>();
    }
    void FixedUpdate()
    {
        PlayerMovement();
        PlayerLookDirection();
    }
    [ExecuteAlways]
    void Update()
    {
        UpdateTimers();
    }

    #region Input System Callbacks
    public void OnJump(InputAction.CallbackContext context)
    {
        Debug.Log("Jump");
        bool onFloor = false;
        RaycastHit2D hit = Physics2D.Raycast(transform.position,Vector2.down,maxJumpActivationDistance,groundLayer);
        Debug.Log(hit);
        if (hit) onFloor = true;
        if (context.started && onFloor && !playerIsBlocking)
        {
            Debug.Log("Actually Jumped");
            rigidbody2D.DOKill();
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
        if (context.started&& dodgeReady && !playerIsBlocking)
        {
            dodgeReady = false;
            rigidbody2D.linearVelocity = Vector3.zero;
            rigidbody2D.angularVelocity = 0f;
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
        if (context.started && attackReady && !playerIsBlocking)
        {
            animator.SetTrigger(Attack);
            attackReady = false;
        } 
    }

    public void OnBlock(InputAction.CallbackContext context)
    {
        if (context.started && blockReady)
        {
            animator.SetBool(Block,true);
            playerIsBlocking = true;
        }
        else if (context.canceled)
        {
            animator.SetBool(Block,false);
            blockReady = false;
            playerIsBlocking = false;
        }
    }
    #endregion

    public void PlayerMovement()
    {
        if(playerIsBlocking) rigidbody2D.linearVelocityX = xMovement*movementSpeed*blockWalkSpeedModifier;
        else if(playerIsWalking) rigidbody2D.linearVelocityX = xMovement*movementSpeed*walkSpeedModifier; 
        else rigidbody2D.linearVelocityX = xMovement*movementSpeed;
    }
    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(attackPoint.position,attackRadius);
        Gizmos.DrawLine(transform.position,transform.position+Vector3.down*maxJumpActivationDistance);
    }
    public void SwingSword()
    {
        Debug.Log("Actually Attack");
        Collider2D[] enemyColliders = Physics2D.OverlapCircleAll(attackPoint.position,attackRadius,enemyLayers);
        if(enemyColliders.Length > 0)
        {
            Debug.Log("We hit enemy!!");

            rigidbody2D.linearVelocity = Vector3.zero;
            rigidbody2D.angularVelocity = 0f;

            if(playerFacingRight) rigidbody2D.DOMove(rigidbody2D.position+(Vector2.left*attackKnockbackDistance),attackKnockbackDuration);
            else rigidbody2D.DOMove(rigidbody2D.position+(Vector2.right*attackKnockbackDistance),attackKnockbackDuration);
        }
    }
    public void PlayerLookDirection()
    {
        if(playerFacingRight) transform.rotation = Quaternion.Euler(0f,0f,0f);
        else transform.rotation = Quaternion.Euler(0f,180f,0f);
    }
    private void UpdateTimers()
    {
        if (!dodgeReady)
        {
            dodgeTimer+=Time.deltaTime;
            if (dodgeTimer >= dodgeCooldownTime)
            {
                dodgeReady = true;
                dodgeTimer = 0f;
            }
        }

        if (!attackReady)
        {
            attackTimer+=Time.deltaTime;
            if (attackTimer >= attackCooldownTime)
            {
                attackReady = true;
                attackTimer = 0f;
            }
        }

        if (!blockReady)
        {
            blockTimer+=Time.deltaTime;
            if (blockTimer >= blockCooldownTime)
            {
                blockReady = true;
                blockTimer = 0f;
            }
        }
    }
}
