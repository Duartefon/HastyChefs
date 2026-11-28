 

using System;
using System.Collections.Generic;
using Sandbox.DuarteFonseca.PlayerStateMachine;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

enum PlayerStates
{
    Ground,
    Air
}
public class PlayerStateMachine : StateMachineNetwork
{
    
    [Header("References")]
    [SerializeField] private GameObject camerasPrefab; // no futuro ver como ser o game manager a lidar com o spawn do player E das cameras e atribuir a camera
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform cameraHolder;
    [SerializeField] private Transform crouchPivot;
    
    private Camera playerCamera;
    private PlayerContext  _context;
    private Dictionary<PlayerStates, IState> _states;

    
    
    

    protected override void OnSpawned()
    {
        Debug.Log("FUI CHAMADO: ");
        SetupCameras();
        if (_context == null ) 
           InitializeContext();
        SetupInput();
       
        _currentState = new PlayerGroundState(_context);
        _states = new Dictionary<PlayerStates, IState>();
        _states.Add(PlayerStates.Ground, new PlayerGroundState(_context));
        _states.Add(PlayerStates.Air, new PlayerAirState(_context));
        
        
        _currentState =  new PlayerGroundState(_context);
        
        
        gameObject.name = networkManager.localPlayer.id.ToString();
        camerasPrefab.name = "CamerasOf " + networkManager.localPlayer.id.ToString();;
    

    }

    private void InitializeContext()
    {
        
        PlayerInput playerInput = GetComponent<PlayerInput>(); 
        PlayerActions playerActions = new PlayerActions(playerInput);
        var rb = GetComponent<Rigidbody>();
        var cs = new PlayerControllerSettings();
        
        _context =  new PlayerContext(
            currentState: _currentState, 
            input: playerActions,
            controllerSettings: cs,
            rigidbody: rb, 
            camera: playerCamera,
            groundLayer: groundLayer
            );
   

    }

    protected override void OnDespawned()
    {
        throw new System.NotImplementedException();
    }
    
    
    private void SetupCameras()
    {
        var camerasInstance  = Instantiate(camerasPrefab);
        playerCamera = camerasInstance.GetComponentInChildren<Camera>();
        CinemachineCamera cinemachineCamera =  camerasInstance.GetComponentInChildren<CinemachineCamera>();
        cinemachineCamera.Follow = cameraHolder;
        cinemachineCamera.name = "CineCamOf " + networkManager.localPlayer.id.ToString();
        Cursor.lockState = CursorLockMode.Locked;
     
    }

    private void SetupInput()
    {
        PlayerInput playerInput = GetComponent<PlayerInput>();
        
        Cursor.lockState = CursorLockMode.Locked;
        _context.Input  =  new PlayerActions(playerInput);
      
    }

    private void OnDrawGizmos()
    {
        Vector3 startPosition = transform.position + _context.ControllerSettings.GroundHeight();
        Gizmos.color = _context.IsGrounded ? Color.green : Color.red;
        Gizmos.DrawSphere(startPosition, radius: _context.ControllerSettings.Radius);
    }


}
