using System;
 

namespace StateMachine
{
    public abstract class State<TState, TContext> : IState 
        where TState : struct, Enum
        where TContext : IEntityContext
    {
        
    
        protected TContext Context;
        //Generic type parameter
        protected Action<TState> ChangeState;

        protected State(TContext context, Action<TState> changeState)
        {
            Context = context;
            ChangeState = changeState;
        }

        public virtual void OnSpawned() {}

        public virtual void OnDespawned() {}

        public virtual void Update(){}

        public virtual void PhysicsUpdate(){}

        public virtual void LateUpdate(){}

        public virtual void OnEnter(){}

        public virtual void OnExit(){}
    }
}
