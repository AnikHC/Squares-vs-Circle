using UnityEngine;

public class PlayerRunState : StateBase
{
    public PlayerRunState (PlayerScript playerScript) : base(playerScript){}
    public override void Enter()
    {
        playerScript.animator.SetBool(playerScript.isRunning,true);
    }
    public override void Update()
    {
    }
    public override void FixedUpdate()
    {
        if (playerScript.xMovement != 0f)
        {
            playerScript.rigidbody2D.linearVelocityX = playerScript.xMovement*playerScript.movementSpeed;
        }
        else
        {
            playerScript.HorizontalFSM.ChangeState(StatesEnum.Idle);
        }
    }

    public override void Exit()
    {
        playerScript.animator.SetBool(playerScript.isRunning,false);
        playerScript.rigidbody2D.linearVelocityX = 0f;
    }

}
