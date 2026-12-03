using UnityEngine;

public class ZombieStateMachine 
{
    public ZombieState Currentstate {get; private set;}

    public void Initialize(ZombieState Startstate)
    {
        Currentstate = Startstate;
        Currentstate.Enter();
    }

    public void ChangeState(ZombieState Newstate)
    {

        Currentstate.Exit();
        Currentstate = Newstate;
        Currentstate.Enter();
    }
}


