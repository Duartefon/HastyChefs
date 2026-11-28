using PurrNet;

namespace Sandbox.DuarteFonseca.PlayerStateMachine
{
    public abstract class StateMachineNetwork : NetworkBehaviour
    {
        protected IState _currentState;
        protected IState _lastCurrentState;
        
    
    
    
        protected abstract override void OnSpawned();

        protected abstract override void OnDespawned();
        
        //On start, if this class gets a null error, it will stop initializing correctly classes that 
        // inherit this one, therefore I have to guard clause the first update cycle against currentState
        // Update is called once per frame
        void Update()
        {
            if(_currentState == null) return;
            if(!isOwner ) return;


           
            _currentState.Update();
        }

        void FixedUpdate()
        {
            if(_currentState == null) return;
            if(!isOwner) return;

            
            _currentState.PhysicsUpdate();
        }


        void LateUpdate()
        {
            if(_currentState == null) return;
            if(!isOwner) return;

            
            _currentState.LateUpdate();
        }
        
        
    
    
    
    }
}
