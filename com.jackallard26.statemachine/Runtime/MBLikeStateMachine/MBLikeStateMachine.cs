public abstract class MBLikeStateMachine<TState, TStateFactoryArg> : StateMachine<TState, TStateFactoryArg>
where TState : State
{
    public MBLikeStateMachine(StateFactory firstStateFactory, TStateFactoryArg stateFactoryArg): 
    base(firstStateFactory, stateFactoryArg){}

    public void Update() {TryRunVoidStateCallback<StateUpdateCallback>();}
    public void FixedUpdate() {TryRunVoidStateCallback<StateFixedUpdateCallback>();}
}