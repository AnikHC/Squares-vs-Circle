using UnityEngine;

public class PlayerIdleState : StateBase
{
    public PlayerIdleState(PlayerScript playerScript):base(playerScript){}
    public override void Enter()
    {
    }
    public override void Update()
    {
        if(playerScript.xMovement!=0) playerScript.HorizontalFSM.ChangeState(StatesEnum.Run);
    }
    public override void FixedUpdate()
    {
        
    }
    public override void Exit()
    {
    }

}
