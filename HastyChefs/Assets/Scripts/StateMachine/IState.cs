namespace StateMachine
{
    public interface  IState
    {
        public void OnSpawned();
        public void OnDespawned();

        public void Update();

        public void PhysicsUpdate();

        public void LateUpdate();

        public void OnEnter();

        public void OnExit();

    }
}
