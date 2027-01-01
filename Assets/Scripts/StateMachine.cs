using System.Collections.Generic;
using Unity.GraphToolkit.Editor;

public class StateMachine 
{
    public StateBase CurrentState { get; private set; }
    private Dictionary<StatesEnum,StateBase> states = new();

    public void RegisterState(StatesEnum playerHorizontalStates, StateBase stateBase)
    {
        states.Add(playerHorizontalStates,stateBase);
    }
    public void ChangeState(StatesEnum nextState)
    {
        if (states.ContainsKey(nextState))
        {
            CurrentState?.Exit();
            CurrentState = states[nextState];
            CurrentState?.Enter();
        }
    }
}
