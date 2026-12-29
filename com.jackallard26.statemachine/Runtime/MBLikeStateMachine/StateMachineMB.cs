using UnityEngine;

public abstract class StateMachineMB<TMachine, TState, TStateFactoryInput> : MonoBehaviour
where TState: State
where TMachine: MBLikeStateMachine<TState, TStateFactoryInput>
{
    protected abstract TMachine CreateStateMachine();
    protected TMachine StateMachine {get; private set;}
    protected readonly StateMachineInitTime InitTime = StateMachineInitTime.AWAKE;

    private void Awake()
    {
        if(InitTime == StateMachineInitTime.AWAKE)
            StateMachine = CreateStateMachine();
    }

    private void Start()
    {
        if(InitTime == StateMachineInitTime.START)
            StateMachine = CreateStateMachine();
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
