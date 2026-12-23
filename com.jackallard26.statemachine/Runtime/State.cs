/// <summary>
/// Represents a state a <c>StateMachine&lt;State&lt; <typeparamref name="TArguments"/> &gt;, <typeparamref name="TArguments"/> &gt;</c> may 
/// occupy.
/// </summary>
/// <typeparam name="TArguments">
/// The data type that state machines will pass into the state's entrance and exit callbacks to differentiate themselves.
/// </typeparam>
public abstract class State<TArguments>
{
    /// <summary>
    /// Called when a state machine transitions into this state, or is constructed with this state as its initial state. 
    /// Does nothing by default.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Note that whenever a state machine calls this method, it will have a state change lock placed on it, so 
    /// any calls to its <c>QueueStateTransition()</c> method will result in the state change being queued at least until this 
    /// method returns.
    /// This guarentees that this state's <c>OnExitState()</c> method will always be called before the next state's 
    /// <c>OnEnterState()</c> method.
    /// </para>
    /// <para>
    /// Also, the state machine's current state field will be set to this state whenever it calls this method.
    /// </para>
    /// </remarks>
    /// <param name="machineData">Parameters passed in from the state machine entering this state.</param>
    protected internal virtual void OnEnterState(TArguments machineData) {}

    /// <summary>
    /// Called when a state machine is transitioning out of this state. Does nothing by default.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Note that when this happens, the the state machine will 
    /// have a state change lock placed on it at least until it completes the new state's <c>OnEnterState()</c> method. 
    /// </para>
    /// <para>
    /// Also, the state machine's current state field will be set to this state whenever it calls this method.
    /// </para>
    /// </remarks>
    /// <param name="machineData">Parameters passed in from the state machine exiting this state.</param>
    protected internal virtual void OnExitState(TArguments machineData) {}
}
