using UnityEngine;

public class PlayerJumpState : StateBase
{
    public PlayerJumpState(PlayerScript playerScript) : base(playerScript){}
    public override void Enter()
    {
        playerScript.rigidbody2D.linearVelocity = Vector2.zero;
        playerScript.rigidbody2D.AddForce(new Vector2(0,playerScript.jumpForce),ForceMode2D.Impulse);
    }
    public override void FixedUpdate()
    {
    }
    public override void Update()
    {
        if (playerScript.onFloor)
        {
            playerScript.VerticalFSM.ChangeState(StatesEnum.Ground);
        }
    }
    public override void Exit()
    {
        playerScript.jumpRequest = false;
    }
}
