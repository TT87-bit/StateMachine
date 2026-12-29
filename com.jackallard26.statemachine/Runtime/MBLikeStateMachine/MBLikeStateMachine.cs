public class MBLikeStateMachine<TState, TStateFactoryInput> : StateMachine<TState, TStateFactoryInput>
where TState : State
{
    public MBLikeStateMachine(StateFactory firstStateFactory, InitStateFactoryArg initStateFactoryArg): 
    base(firstStateFactory, initStateFactoryArg){}
    public MBLikeStateMachine(StateFactory firstStateFactory, TStateFactoryInput stateFactoryArg): 
    base(firstStateFactory, stateFactoryArg){}

    public void Update() {TryRunVoidStateCallback<StateUpdateCallback>();}
    public void FixedUpdate() {TryRunVoidStateCallback<StateFixedUpdateCallback>();}
}