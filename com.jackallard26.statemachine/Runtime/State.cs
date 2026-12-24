/// <summary>
/// Represents a state a <c>StateMachine</c> may occupy.
/// </summary>
/// <remarks>
/// <para>
/// A new instance will be created each time a state machine enters a state of the type indicated by the class. This allows 
/// <c>State</c>s to contain data specific to the state machine calling its methods, a specific instance of an action being performed, 
/// etc. Typically, the <c>StateFactory</c> that constructs a <c>State</c> is responsible for assigning that data to the state.
/// </para><para>
/// States are not meant to be constructed except by <c>StateFactory</c>s. To enforce this, try making the constructors for 
/// subclasses <c>internal</c> and placing the corresponding factory class(es) in the same assembly. The only way to "assign" a 
/// state to a state machine is through the machine's constructor or <c>QueueStateTransition()</c> method, which each take a 
/// <c>StateFactory</c> to construct the new <c>State</c> as an argument.
/// </para>
/// </remarks>
public abstract class State
{
    /// <summary>
    /// Called when a state machine transitions into this state, or is constructed with this state as its initial state. 
    /// Does nothing by default.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Note that whenever a state machine calls this method, it will have a state change lock placed on it, so 
    /// any calls to its <c>QueueStateTransition()</c> method will result in the state change being queued at least until this 
    /// method finishes.
    /// This guarentees that this state's <c>Exit()</c> method will always be called before the next state's 
    /// <c>Enter()</c> method.
    /// </para>
    /// <para>
    /// Also, when called through normal means, the calling <c>StateMachine</c>'s <c>CurrentState</c> property will be <c>this</c>.
    /// </para>
    /// </remarks>
    protected internal virtual void Enter() {}

    /// <summary>
    /// Called when a state machine is transitioning out of this state. Does nothing by default.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Note that when this happens, the the state machine will 
    /// have a state change lock placed on it at least until it exits the new state's <c>Enter()</c> method. 
    /// </para>
    /// <para>
    /// Also, when called through normal means, the calling <c>StateMachine</c>'s <c>CurrentState</c> property will be the state it
    /// will next enter. If a subclass has some way to access that property, it can be used to define different exit behavior 
    /// depending on what state is being entered next.
    /// </para>
    /// </remarks>
    protected internal virtual void Exit() {}
}
