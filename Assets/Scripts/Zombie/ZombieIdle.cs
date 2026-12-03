using UnityEngine;

public class ZombieIdle : ZombieState
{
    private float startTime;
    private float duration = 2f;

    public ZombieIdle(Zombie zombie, ZombieStateMachine stateMachine, string AnimBool)
    :base(zombie, stateMachine, AnimBool)
    {}

    public override void Enter()
    {
        base.Enter();
        startTime = Time.time;
        if(zombie.target == zombie.posA)
        {
            Vector2 dir = (zombie.posA.position - zombie.transform.position).normalized;
            zombie.rotator.SetDirection(dir);
        }
        else if(zombie.target == zombie.posB)
        {
            Vector2 dir = (zombie.posB.position - zombie.transform.position).normalized;
            zombie.rotator.SetDirection(dir);
        }
        
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();  
        
        if(Time.time >= startTime + duration)
        {
            stateMachine.ChangeState(zombie.RoamState);
        }

        else if(zombie.playerTarget == true)
        {
            stateMachine.ChangeState(zombie.ChaseState);
        }

    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        zombie.Move(Vector2.zero, 0f);

        
    }

}    