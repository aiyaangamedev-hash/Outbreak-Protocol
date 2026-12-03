using UnityEngine;

public class ZombieChase : ZombieState
{
    private float chaseSpeed = 9f;
    public ZombieChase(Zombie zombie, ZombieStateMachine stateMachine, string AnimBool)
        : base(zombie, stateMachine, AnimBool)
    { }
    public override void Enter()
    {
        base.Enter();
        Debug.Log("ENTER CHASE");
    }
    
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if(zombie.collision == true)
        {
            zombie.player.Die();
        }

        if(!zombie.playerTarget)
        {
            stateMachine.ChangeState(zombie.RoamState);
        }
    }
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        Vector2 direction = (zombie.player.transform.position - zombie.transform.position).normalized;
        zombie.Move(direction, chaseSpeed);
        zombie.rotator.SetDirection(direction);
        
    }
}