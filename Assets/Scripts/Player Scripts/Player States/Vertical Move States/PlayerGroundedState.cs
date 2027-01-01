using UnityEngine;

public class PlayerGroundedState : StateBase
{
    public PlayerGroundedState(PlayerScript playerScript) : base(playerScript){}
    public override void Enter()
    {
    }

    public override void FixedUpdate()
    {
    }

    public override void Update()
    {
        if (playerScript.onFloor && playerScript.jumpRequest)
        {
            playerScript.VerticalFSM.ChangeState(StatesEnum.Jump);
        }
        playerScript.jumpRequest = false;
    }

    public override void Exit()
    {
    }
}
