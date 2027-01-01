using UnityEngine;

public abstract class StateBase
{
    protected PlayerScript playerScript; 

    public StateBase(PlayerScript playerScript)
    {
        this.playerScript = playerScript;
    }
    public abstract void Enter();
    public abstract void Update();
    public abstract void FixedUpdate();
    public abstract void Exit();
}
