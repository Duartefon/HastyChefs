namespace Sandbox.DuarteFonseca.PlayerStateMachine
{
    public interface  IState 
    {
        public void OnSpawned() {}
        public void OnDespawned() {}
    
        public void Update(){}
    
        public void PhysicsUpdate(){}
        
        public void LateUpdate(){}

        public void OnEnter(){}
    
        public void OnExit(){}

    }
}
