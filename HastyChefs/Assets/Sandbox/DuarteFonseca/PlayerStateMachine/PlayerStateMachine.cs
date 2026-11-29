 

using System;
using System.Collections.Generic;
using Sandbox.DuarteFonseca.PlayerStateMachine;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public enum PlayerStates
{
    Ground,
    Air
}
public class PlayerStateMachine : StateMachineNetwork
{
    
    [Header("References")]
    [SerializeField] private MovementSettings _movementSettings;
    
    [SerializeField] private GameObject camerasPrefab; // no futuro ver como ser o game manager a lidar com o spawn do player E das cameras e atribuir a camera
    [SerializeField] private LayerMask groundLayer;
    [FormerlySerializedAs("cameraHolder")] [SerializeField] private Transform cameraPivot;
    [SerializeField] private Transform crouchPivot;
    
    private Camera playerCamera;
    private PlayerContext  _context;
    
    private Dictionary<PlayerStates, IState> _states;

    //Read-Only Property
    public PlayerContext Context => _context;
    
    
    private Action<PlayerStates> _changeState;
    

    protected override void OnSpawned()
    {
        //this is essential otherwise another player can control me
        if (!isOwner) return;
        

        _changeState += OnChangeState;
        
        SetupCameras();
        if (_context == null ) 
           InitializeContext();
        SetupInput();
        
        
        
        _states = new Dictionary<PlayerStates, IState>
        {
            { PlayerStates.Ground, new PlayerGroundState(_context, _changeState, capsuleCollider: GetComponent<CapsuleCollider>(), cameraPivot: cameraPivot, crouchPivot: crouchPivot) },
            { PlayerStates.Air, new PlayerAirState(_context, _changeState) },
        };


        CurrentState =  _states[PlayerStates.Ground];
        
        
        gameObject.name = networkManager.localPlayer.id.ToString();
        camerasPrefab.name = "CamerasOf " + networkManager.localPlayer.id.ToString();
        
    

    }

    private void OnChangeState(PlayerStates newState)
    {
        base.OnChangeState(_states[newState]);
        
    }


    private void InitializeContext()
    {
        
        PlayerInput playerInput = GetComponent<PlayerInput>(); 
        PlayerActions playerActions = new PlayerActions(playerInput);
        var rb = GetComponent<Rigidbody>();
        var cs = new PlayerControllerSettings();
        
        _context =  new PlayerContext(
            currentState: CurrentState, 
            input: playerActions,
            controllerSettings: cs,
            rigidbody: rb, 
            camera: playerCamera,
            groundLayer: groundLayer
            );
   
        Context.ControllerSettings.UpdatePlayercontrollerSettings(movementSettings: _movementSettings);

    }

    protected override void OnDespawned()
    {
        _changeState -= OnChangeState;
    }

 


    private void SetupCameras()
    {
        var camerasInstance  = Instantiate(camerasPrefab);
        playerCamera = camerasInstance.GetComponentInChildren<Camera>();
        CinemachineCamera cinemachineCamera =  camerasInstance.GetComponentInChildren<CinemachineCamera>();
        cinemachineCamera.Follow = cameraPivot;
        cinemachineCamera.name = "CineCamOf " + networkManager.localPlayer.id.ToString();
        Cursor.lockState = CursorLockMode.Locked;
     
    }

    private void SetupInput()
    {
        PlayerInput playerInput = GetComponent<PlayerInput>();
        
        Cursor.lockState = CursorLockMode.Locked;
        _context.Input  =  new PlayerActions(playerInput);
      
    }

    private void Update()
    {
        Debug.Log($"CurrentState: {CurrentState}, IsGrounded: {_context.IsGrounded} ");
        #if UNITY_EDITOR
        if(_context != null ) 
            Context.ControllerSettings.UpdatePlayercontrollerSettings(movementSettings: _movementSettings);
        #endif
    }


    private void OnDrawGizmos()
    {

       Context.DrawGizmos();
    }


}
