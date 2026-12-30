using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;
using Unity.VisualScripting;

public class PlayerScript : MonoBehaviour
{
    private readonly int Attack = Animator.StringToHash("Attack");
    private readonly int isRunning = Animator.StringToHash("isRunning");
    private readonly int YMove = Animator.StringToHash("Y Movement");
    private readonly int onFloorAnim = Animator.StringToHash("OnFloor");
    private Rigidbody2D rigidbody2D;
    private Animator animator;
    private float xMovement;
    private bool playerFacingRight = true;

    [Header("Player Movement Settings")]
    [SerializeField] private float movementSpeed = 1f;

    [Header("Player Jump Settings")]
    [SerializeField] private float jumpForce = 100f;
    [SerializeField] private float maxJumpActivationDistance = 0.1f;

    [Header("Player Attack Settings")]
    [SerializeField] private float attackRadius = 1f;
    [SerializeField] private float attackCooldownTime = 0.2f;
    [SerializeField] private float attackKnockbackDistance = 1f;
    [SerializeField] private float attackKnockbackDuration = 0.2f;
    [SerializeField] private Transform attackPoint;


    [Header("Layer Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask enemyLayers;
    [SerializeField] private LayerMask enemyAttackHitbox;

    
    private float attackTimer = 0f;
    private bool attackReady = true;
    [SerializeField]private bool onFloor = false;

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
        OnFloorCheck();

        //on Floor Check for animator component
        if(onFloor) animator.SetBool(onFloorAnim,true);
        else animator.SetBool(onFloorAnim,false);
    }

    #region Input System Callbacks
    public void OnJump(InputAction.CallbackContext context)
    {
        Debug.Log("Jump");
        if (context.started && onFloor)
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

    public void OnAttack(InputAction.CallbackContext context)
    {
        Debug.Log("Attack");
        if (context.started && attackReady)
        {
            animator.SetTrigger(Attack);
            attackReady = false;
        } 
    }
    #endregion

    public void PlayerMovement()
    {
        rigidbody2D.linearVelocityX = xMovement*movementSpeed;
        if(xMovement!=0f) animator.SetBool(isRunning,true);
        else animator.SetBool(isRunning,false);

        animator.SetFloat(YMove,rigidbody2D.linearVelocityY);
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

        if (!attackReady)
        {
            attackTimer+=Time.deltaTime;
            if (attackTimer >= attackCooldownTime)
            {
                attackReady = true;
                attackTimer = 0f;
            }
        }
    }
    private void OnFloorCheck()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position,Vector2.down,maxJumpActivationDistance,groundLayer);
        if (hit)
        {
            onFloor = true;
            Debug.Log("Hitting");
        }
        else
        {
            onFloor = false;
            Debug.Log("Not Hitting");
        }
    }
}
