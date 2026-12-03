using UnityEngine;

public class PlayerStateMachine 
{
    public PlayerState Currentstate {get; private set;}

    public void Initialize(PlayerState Startstate)
    {
        Currentstate = Startstate;
        Currentstate.Enter();
    }

    public void ChangeState(PlayerState Newstate)
    {
        Currentstate.Exit();
        Currentstate = Newstate;
        Currentstate.Enter();
    }
}
