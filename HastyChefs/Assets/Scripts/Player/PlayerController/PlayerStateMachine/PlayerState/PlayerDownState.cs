using System;
using Player.PlayerController.PlayerStateMachine;
using UnityEngine;

namespace HastyChefs.Player.PlayerController.PlayerStateMachine.PlayerState
{
    public class PlayerDownState : PlayerState

    {

            
        public PlayerDownState(PlayerContext playerContext,  Action<PlayerStates>  changeState) : base(playerContext, changeState)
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
}
