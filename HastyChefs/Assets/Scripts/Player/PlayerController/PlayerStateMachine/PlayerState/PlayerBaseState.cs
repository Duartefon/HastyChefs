using System;
using Player.PlayerController.PlayerStateMachine;
using StateMachine;

namespace HastyChefs.Player.PlayerController.PlayerStateMachine.PlayerState
{
    public abstract class PlayerState : State<PlayerStates, PlayerContext>
    {
        protected PlayerState(PlayerContext context, Action<PlayerStates> changeState) 
            : base(context, changeState) { }
    }

}
