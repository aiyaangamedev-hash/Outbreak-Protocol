using UnityEngine;

public class PlayerRun : PlayerState
{

    private float movespeed = 6f;


    public PlayerRun(Player player, PlayerStateMachine stateMachine, string Animbool)
    :base (player, stateMachine, Animbool)
    {
        
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if(player.movement == Vector2.zero)
        {
            stateMachine.ChangeState(player.IdleState);
        }
        
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        player.Move(player.movement, movespeed);
    }

    
    
} 