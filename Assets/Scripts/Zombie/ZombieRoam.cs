using UnityEngine;

public class ZombieRoam : ZombieState
{
    
    private float distance;
    private float Speed = 4f;

    public ZombieRoam(Zombie zombie, ZombieStateMachine stateMachine, string AnimBool)
    :base(zombie, stateMachine, AnimBool)
    {}
    
    public override void Enter()
    {
        base.Enter();
        float distA = Vector2.Distance(zombie.transform.position, zombie.posA.position);
        float distB = Vector2.Distance(zombie.transform.position, zombie.posB.position);
        zombie.target = distA > distB ? zombie.posA : zombie.posB;
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        distance = Vector2.Distance(zombie.transform.position, zombie.target.position); 
        if(distance < 1.2f)
        {
            stateMachine.ChangeState(zombie.IdleState);
        }

        else if(zombie.playerTarget == true)
        {
            stateMachine.ChangeState(zombie.ChaseState);
        }

        
    }
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        Vector2 direction = (zombie.target.position - zombie.transform.position).normalized;
        zombie.Move(direction, Speed);
        zombie.rotator.SetDirection(direction);
    }
}    