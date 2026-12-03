using UnityEngine;

public class ZombieState : MonoBehaviour
{
    protected Zombie zombie;
    protected ZombieStateMachine stateMachine;
    protected string Animbool;

    public ZombieState(Zombie zombie, ZombieStateMachine stateMachine, string Animbool)
    {
        this.zombie = zombie;
        this.stateMachine = stateMachine;
        this.Animbool = Animbool;
    }

    public virtual void Enter()
    {
       zombie.AnimBool.SetBool(Animbool, true);
    }

    public virtual void LogicUpdate()
    {}

    public virtual void PhysicsUpdate()
    {}

    public virtual void Exit()
    {
       zombie.AnimBool.SetBool(Animbool, false);
    }
}
