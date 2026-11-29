using System;
using PurrNet;
using Unity.VisualScripting;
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
        }

  

        //On start, if this class gets a null error, it will stop initializing correctly classes that 
        // inherit this one, therefore I have to guard clause the first update cycle against currentState
        // Update is called once per frame
        private void Update()
        {
            
            Debug.Log("ESTOU A SER CHAMADO NO STATE MACHINE NETWORK");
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
