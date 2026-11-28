using Sandbox.DuarteFonseca.PlayerStateMachine;
using UnityEngine;

public class PlayerAirState : IState
{
    private PlayerContext _playerContext;

    
    public PlayerAirState(PlayerContext playerContext)
    {
        _playerContext =  playerContext;
    }
}
