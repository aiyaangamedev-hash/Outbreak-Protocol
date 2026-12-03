using UnityEngine;

public class PlayerState 
{
    protected Player player;
    protected PlayerStateMachine stateMachine;
    protected string Animbool;

 public PlayerState(Player player, PlayerStateMachine stateMachine, string Animbool)
 {
    this.player = player;
    this.stateMachine = stateMachine;
    this.Animbool = Animbool;
 }

    public virtual void Enter()
    {
        player.AnimBool.SetBool(Animbool, true);
    }

    public virtual void LogicUpdate()
    {}

    public virtual void PhysicsUpdate()
    {}

    public virtual void Exit()
    {
        player.AnimBool.SetBool(Animbool, false);
    }

}
