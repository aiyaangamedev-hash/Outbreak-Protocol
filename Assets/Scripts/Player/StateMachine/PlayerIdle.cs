using UnityEngine;

public class PlayerIdle : PlayerState
{


    public PlayerIdle(Player player, PlayerStateMachine stateMachine, string Animbool)
    :base (player, stateMachine, Animbool)
    {
        
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if(player.movement != Vector2.zero)
        {
            stateMachine.ChangeState(player.RunState);
        }
         
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        player.Move(Vector2.zero , 0f);
    }
    
    
} 