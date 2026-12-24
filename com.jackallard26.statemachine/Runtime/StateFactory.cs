public abstract class StateFactory<TInput, TState> where TState: State
{
    /// <summary>
    /// Called by a <c>StateMachine</c> when this factory is being dequeued from the machine's transition queue.
    /// Constructs a new <c><typeparamref name="TState"/></c> using <c>input</c> to "bind" it to the <c>StateMachine</c>'s data.
    /// </summary>
    /// <remarks>
    /// More precisely, this method will be called just before the <c>StateMachine</c> calls its current state's exit method.
    /// </remarks>
    /// <param name="input">An object passed from the <c>StateMachine</c> that will enter the returned state. Contains at least 
    /// some of the data the machine controls/has access to.</param>
    /// <returns>The state object the state machine will enter.</returns>
    protected abstract internal TState CreateState(TInput input);
}