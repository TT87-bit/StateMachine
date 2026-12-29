public static class GuaranteedStateCallbackRunners
{
    public static void RunVoidStateCallback<TState, TCallback, TInput>(this StateMachine<TState, object> machine, TInput input)
    where TCallback: VoidStateCallback<TInput>
    where TState: State, IDefinesVoidStateCallback<TCallback, TInput>
    {
        machine.LockStateChanges(()=>{machine.CurrentState.Callback(input);});
    }

    public static void RunStateCallback<TState, TCallback>(this StateMachine<TState, object> machine)
    where TCallback: StateCallback
    where TState: State, IDefinesStateCallback<TCallback>
    {
        machine.LockStateChanges(()=>{machine.CurrentState.Callback();});
    }

    public static TOutput RunStateCallback<TState, TCallback, TOutput>(this StateMachine<TState, object> machine)
    where TCallback: StateCallback<TOutput>
    where TState: State, IDefinesStateCallback<TCallback, TOutput>
    {
        machine.IncrementTransitionLocks();
        TOutput output = machine.CurrentState.Callback();
        machine.DecrementTransitionLocks();
        return output;
    }

    public static TOutput RunStateCallback<TState, TCallback, TInput, TOutput>(this StateMachine<TState, object> machine, TInput input)
    where TCallback: StateCallback<TInput, TOutput>
    where TState: State, IDefinesStateCallback<TCallback, TInput, TOutput>
    {
        machine.IncrementTransitionLocks();
        TOutput output = machine.CurrentState.Callback(input);
        machine.DecrementTransitionLocks();
        return output;
    }
}