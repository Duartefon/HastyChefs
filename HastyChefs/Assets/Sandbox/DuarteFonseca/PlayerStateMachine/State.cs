using System;
using Sandbox.DuarteFonseca.PlayerStateMachine;
using UnityEngine;

public abstract class State : IState
{
    protected PlayerContext Context;
    protected Action<PlayerStates> ChangeState;

    public virtual void OnSpawned()
    {
    }

    public virtual void OnDespawned()
    {
    }

    public virtual void PhysicsUpdate()
    {
    }

    public virtual void LateUpdate()
    {
    }

    public virtual void OnEnter()
    {
    }

    public virtual void OnExit()
    {
    }
}
