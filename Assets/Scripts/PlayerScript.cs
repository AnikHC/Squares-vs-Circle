using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    private new Rigidbody2D rigidbody2D;
    private PlayerInput playerInput;
    private new BoxCollider2D collider2D;
    private float xMovement;
    private bool playerFacingRight = true;
    private bool playerIsWalking = false;
    private bool onFloor = true;

    [Header("Player Action Variables")]
    [SerializeField] private float movementSpeed = 1f;
    [SerializeField] [Range(0,1)] private float walkSpeedModifier = 0.5f;
    [SerializeField] private float jumpForce = 100f;
    [SerializeField] private float dodgeDistance = 1f;

    void Awake()
    {
        rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
        playerInput = gameObject.GetComponent<PlayerInput>();
        collider2D = gameObject.GetComponent<BoxCollider2D>();
    }
    void FixedUpdate()
    {
        PlayerMovement();
    }

    #region Input System Callbacks
    public void OnJump(InputAction.CallbackContext context)
    {
        Debug.Log("Jump");
        if (context.started && onFloor)
        {
            Debug.Log("Actually Jumped");
            rigidbody2D.AddForce(new Vector2(0,jumpForce));
        }
    }
    public void OnMovement(InputAction.CallbackContext context)
    {
        xMovement = context.ReadValue<float>();
        if(xMovement<0) playerFacingRight = false;
        else if(xMovement>0) playerFacingRight = true;
        Debug.Log(xMovement);
    }
    public void OnDodge(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if(playerFacingRight) rigidbody2D.MovePosition(new Vector2(transform.position.x+dodgeDistance,transform.position.y));
            else rigidbody2D.MovePosition(new Vector2(transform.position.x-dodgeDistance,transform.position.y));
        }
    }
    public void OnWalk(InputAction.CallbackContext context)
    {
        if (context.started) playerIsWalking = true;
        else if (context.canceled) playerIsWalking = false;
    }
    #endregion

    public void PlayerMovement()
    {
        if(!playerIsWalking) rigidbody2D.linearVelocityX = xMovement*movementSpeed;
        else rigidbody2D.linearVelocityX = xMovement*movementSpeed*walkSpeedModifier;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Floor")) onFloor = true;
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Floor")) onFloor = false;
    }
}
