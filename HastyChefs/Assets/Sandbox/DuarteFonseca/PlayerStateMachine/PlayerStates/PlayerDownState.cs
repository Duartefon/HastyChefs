using System;
using Sandbox.DuarteFonseca.PlayerStateMachine;
using UnityEngine;

public class PlayerDownState : State
{

    
    public PlayerDownState(PlayerContext playerContext,  Action<PlayerStates> changeState)
    {
        
        Debug.Log("Down STATE CREATED");
        Context =  playerContext;
        
        ChangeState = changeState;
  
        
    }

    public override void PhysicsUpdate()
    {
        if (Context.IsDowned) return;
        //TODO: Change to last state
        ChangeState(PlayerStates.Ground);
    }
    
 
}
