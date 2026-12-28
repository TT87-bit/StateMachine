using System;

/// <summary>
/// Represents a state a <c>StateMachine</c> may occupy.
/// </summary>
/// <remarks>
/// <para>
/// A new <c>State</c> instance must be created each time a <c>StateMachine</c> needs to enter it, or an error will be thrown.
/// This ensures that the only object with a reference to the <c>State</c> will be the <c>StateMachine</c> occupying it, and that each
/// <c>State</c> instance will only be used by that state machine.
/// </para><para>
/// Since each <c>State</c> belongs to a single, specific <c>StateMachine</c>, subclasses can have instance variables describing that
/// state machine and what it controls. These variables will generally be initialized by the <c>StateFactory</c> that constructs the
/// <c>State</c> from within the <c>StateMachine</c> constructor or <c>StateMachine.QueueStateTransition()</c>.
/// </para>
/// </remarks>
public abstract class State
{
    private bool assigned = false;

    internal void AlreadyAssignedCheck()
    {
        if(assigned)
            throw new Exception("Attempted to \"enter\" a State object that has already been entered before. A new State object " +
            "should be constructed each time a StateMachine needs to enter one.");
        assigned = true;
    }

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
