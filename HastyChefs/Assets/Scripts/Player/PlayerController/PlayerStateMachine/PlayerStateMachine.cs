using System;
using System.Collections.Generic;
using HastyChefs.Player.PlayerController.PlayerStateMachine.PlayerState;
using HastyChefs.Player.PlayerController.Settings;
using HastyChefs.Player.UI;
using HastyChefs.Player.Vitals;
using Input;
using Player.PlayerController.PlayerStateMachine;
using StateMachine;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace HastyChefs.Player.PlayerController.PlayerStateMachine
{
    public enum PlayerStates
    {
        Downed,
        Ground,
        Air,
        Seated
    }

    /// <summary>
    /// PlayerStateMachine that inherits from StateMachineNetwork, that has all the methods a usual FSM Has.
    /// NOTE: State.Update is not working from the base calss StateMachineNetwork. No Idea why... 
    /// </summary>

    [RequireComponent(typeof(Stamina), typeof(Health), typeof(Downed) )]
    [RequireComponent(typeof(PlayerHUD), typeof(PlayerInteractor))]
    public class PlayerStateMachine : StateMachineNetwork
    {
    
        [Header("References")]
        [SerializeField] private MovementSettings _movementSettings;
        [SerializeField] private SpringForceSettings _springUprightSettings;
        [SerializeField] private CheckGroundSettings checkSettings;
   
        [SerializeField] private HeadBob headBob;
    
        [SerializeField] private GameObject playerModel; // no futuro ver como ser o game manager a lidar com o spawn do player E das cameras e atribuir a camera
        [SerializeField] private GameObject camerasPrefab; // no futuro ver como ser o game manager a lidar com o spawn do player E das cameras e atribuir a camera
        [SerializeField] private LayerMask groundLayer;
        [FormerlySerializedAs("cameraHolder")] [SerializeField] private Transform cameraPivot;
        [SerializeField] private Transform crouchPivot;
    
        [SerializeField] private Stamina stamina;
        [SerializeField] private Downed downed;
        [SerializeField] private DownedVisual _downedVisual;

        private Transform _seatAnchor;
        public bool IsSeated => _seatAnchor != null;
    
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
        
            GetComponent<PlayerInteractor>().Camera = Context.Camera;
        
        
        
        
            _states = new Dictionary<PlayerStates, IState>
            {
                { PlayerStates.Downed, new PlayerDownState(_context, _changeState) },
            
                { PlayerStates.Ground, new PlayerGroundState(
                    _context, 
                    _changeState, 
                    capsuleCollider: GetComponent<CapsuleCollider>(),
                    cameraPivot: cameraPivot, 
                    crouchPivot: crouchPivot,
                    stamina:  stamina,
                    springUprightSettings: _springUprightSettings
               
                 
                ) },
            
                { PlayerStates.Air, new PlayerAirState(_context, _changeState) },

                { PlayerStates.Seated, new PlayerSeatedState(
                    _context,
                    _changeState,
                    capsuleCollider: GetComponent<CapsuleCollider>()
                ) },
            };


            CurrentState =  _states[PlayerStates.Ground];
        
        
            gameObject.name = networkManager.localPlayer.id.ToString();
            camerasPrefab.name = "CamerasOf " + networkManager.localPlayer.id.ToString();
        
    

        }

        protected override void OnDespawned(bool asServer)
        {
            base.OnDespawned(asServer);
            Cursor.lockState = CursorLockMode.None;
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
   
            _context.SpringForceSettings = _springUprightSettings;
            _context.GroundCheckSettings = checkSettings;
        
            Context.ControllerSettings.UpdatePlayercontrollerSettings(movementSettings: _movementSettings);
        
        
        
        
            _context.Downed = downed;
            _downedVisual.cameraTransform = cameraPivot;
        
        
            _context.SetPlayerModel(cameraPivot: cameraPivot, model: playerModel);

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

            headBob.SetCamera(cameraPivot);

        }

        private void SetupInput()
        {
            PlayerInput playerInput = GetComponent<PlayerInput>();
        
            Cursor.lockState = CursorLockMode.Locked;
            _context.Input  =  new PlayerActions(playerInput);
      
        }

        public void EnterSeat(Transform seatAnchor)
        {
            Debug.Log("here");
            ((PlayerSeatedState)_states[PlayerStates.Seated]).SeatAnchor = seatAnchor;
            OnChangeState(PlayerStates.Seated);
        }

        public void ExitSeat(Vector3 exitPosition)
        {
            var rb = GetComponent<Rigidbody>();
            rb.position = exitPosition;
            transform.position = exitPosition;

            OnChangeState(PlayerStates.Ground);
        }

        private void Update()
        {
        
#if UNITY_EDITOR
            if (_context != null)
            {
                Context.ControllerSettings.UpdatePlayercontrollerSettings(movementSettings: _movementSettings);
           

            }
#endif
        }


        private void OnDrawGizmos()
        {
            Context?.DrawGizmos();
        }


    }
}