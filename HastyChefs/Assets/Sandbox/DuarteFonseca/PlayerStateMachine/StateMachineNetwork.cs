using System;
using PurrNet;
using UnityEngine;

namespace Sandbox.DuarteFonseca.PlayerStateMachine
{
    public abstract class StateMachineNetwork : NetworkBehaviour
    {
        protected IState CurrentState;
        protected IState LastCurrentState;
        
    

    
        protected abstract override void OnSpawned();

        protected abstract override void OnDespawned();



        protected void OnChangeState(IState newState)
        {
            if (CurrentState == newState || !isOwner) return;
            LastCurrentState =  CurrentState;
            CurrentState = newState;
            
            LastCurrentState.OnExit();
            CurrentState.OnEnter();
            
        }

  

        //On start, if this class gets a null error, it will stop initializing correctly classes that 
        // inherit this one, therefore I have to guard clause the first update cycle against currentState
        // Update is called once per frame
        
        //o update em si não esta a ser chamado e eu não percebo o porque

        private void Update()
        {
            if(CurrentState == null) return;
            if(!isOwner ) return;


           
            CurrentState.Update();

        }

        void FixedUpdate()
        {
            if(CurrentState == null) return;
            if(!isOwner) return;

            CurrentState.PhysicsUpdate();
            
            
        }


        void LateUpdate()
        {

            if(CurrentState == null) return;
            if(!isOwner) return;

            
            CurrentState.LateUpdate();
        }
        
        
    
    
    
    }
}
