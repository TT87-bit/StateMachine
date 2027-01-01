using System;
using UnityEngine;

public abstract class StateMachineMB<TMachine, TState, TStateFactoryInput> : MonoBehaviour
where TState: State
where TMachine: MBLikeStateMachine<TState, TStateFactoryInput>
{
    private TMachine _stateMachine;
    protected TMachine StateMachine 
    {
        get {return _stateMachine;}
        set
        {
            if(_stateMachine != null)
                throw new Exception("Attempted to set a StateMachineMB's StateMachine property multiple times");
            else _stateMachine = value;
        }
    }
    protected readonly StateMachineInitTime InitTime = StateMachineInitTime.AWAKE;

    protected abstract TMachine CreateStateMachine();
    private void InitStateMachine()
    {
        TMachine stateMachine = CreateStateMachine();
        StateMachine ??= stateMachine;
    }

    private void Awake()
    {
        if(InitTime == StateMachineInitTime.AWAKE)
            InitStateMachine();
    }

    private void Start()
    {
        if(InitTime == StateMachineInitTime.START)
            InitStateMachine();
    }

    protected void Update()
    {
        StateMachine.Update();
    }

    protected void FixedUpdate()
    {
        StateMachine.FixedUpdate();
    }

    protected enum StateMachineInitTime
    {
        START, AWAKE
    }
}
