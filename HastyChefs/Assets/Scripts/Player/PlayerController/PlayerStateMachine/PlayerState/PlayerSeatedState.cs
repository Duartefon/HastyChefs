using System;
using HastyChefs.Player.PlayerController.PlayerStateMachine;
using HastyChefs.Player.PlayerController.PlayerStateMachine.PlayerState;
using Player.PlayerController.PlayerStateMachine;
using UnityEngine;

public class PlayerSeatedState : PlayerState
{
    private readonly CapsuleCollider _collider;

    public Transform SeatAnchor { get; set; }

    public PlayerSeatedState(PlayerContext playerContext, Action<PlayerStates> changeState, CapsuleCollider capsuleCollider)
        : base(context: playerContext, changeState: changeState)
    {
        Context = playerContext;
        ChangeState = changeState;
        _collider = capsuleCollider;
    }

    public override void OnEnter()
    {
        var rb = Context.Rigidbody;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        _collider.enabled = false;
    }

    public override void PhysicsUpdate()
    {
        if (SeatAnchor == null) return;
        Context.Rigidbody.position = SeatAnchor.position;
        Context.Rigidbody.rotation = SeatAnchor.rotation;
    }

    public override void OnExit()
    {
        var rb = Context.Rigidbody;
        rb.isKinematic = false;
        _collider.enabled = true;
        SeatAnchor = null;
    }
}