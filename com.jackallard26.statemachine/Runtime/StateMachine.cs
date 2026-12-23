using System;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Represents a state machine that, at any given moment, is in a specific state of type
/// <c><typeparamref name="TState"/>&lt;<typeparamref name="TStateFunctionArgument"/>&gt;</c>
/// </summary>
/// <remarks>
/// <para>
/// <c>StateMachine</c>s never enter states until they're fully done entering and exiting their previous state. If told to enter a 
/// new state (through <c>QueueStateTransition()</c>) while in the middle of transitioning (e.g. due to a state calling 
/// <c>QueueStateTransition()</c> in its <c>OnEnterState()</c> method), it will place the transition in a queue to perform once 
/// it's ready. <c>StateMachine.LockStateChange()</c> can also be used to delay transitions.
/// </para>
/// </remarks>
/// <typeparam name="TState">The type of state this machine can be in.</typeparam>
/// <typeparam name="TStateFunctionArgument">
/// The data type the machine's states take as arguments for their exiting and entering callbacks.
/// </typeparam>
public abstract class StateMachine<TState, TStateFunctionArgument> where TState: State<TStateFunctionArgument>
{
    private TState currentState;
    private readonly Queue<TState> queuedTransitions = new();
    protected delegate void DoWhileLocked();

    /// <summary>
    /// Used to construct <c>standardStateArg</c> while the state machine is itself being constructed.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The state machine being constructed is provided as an argument in case <c>TStateFunctionArgument</c> is supposed
    /// to contain a reference to the <c>StateMachine</c> in question. 
    /// </para><para>
    /// Queueing state transitions on <c>newStateMachine</c> through this delegate is not allowed.
    /// </para><para>
    /// When this is called normally, <c>newStateMachine.GetState()</c> will return the state <c>newStateMachine</c> is about
    /// to enter as its first state, and <c>standardStateArg</c> will obviously be null.
    /// </para>
    /// </remarks>
    /// <param name="newStateMachine">The state machine being constructed.</param>
    /// <returns>The object to permanently serve as <c>standardStateArg</c>.</returns>
    public delegate TStateFunctionArgument 
    StateFunctionArgFactory(StateMachine<TState, TStateFunctionArgument> newStateMachine);

    /// <summary>
    /// The state machine will pass this into all calls to all <c>OnEnterState()</c> and <c>OnExitState()</c> calls.
    /// </summary>
    protected readonly TStateFunctionArgument standardStateArg;
    private readonly bool initialized = false;
    internal uint transitionLockCount = 0;

    /// <summary>
    /// Constructs the <c><typeparamref name="TStateFunctionArgument"/></c> the new <c>StateMachine</c> will pass into all
    /// <c>OnEnterState()</c> and <c>OnExitState()</c> calls via <c>constructStateArg</c>, then enters <c>initialState</c>.
    /// See the documentation for <c>StateFunctionArgFactory</c> for more info.
    /// </summary>
    /// <param name="initialState">The state the new state machine will start out in.</param>
    /// <param name="constructStateArg"></param>
    /// <seealso cref="StateFunctionArgFactory"/>
    public StateMachine(TState initialState, StateFunctionArgFactory constructStateArg)
    {
        currentState = initialState;
        standardStateArg = constructStateArg(this);
        initialized = true;
        LockStateChanges(() =>
        {
            initialState.OnEnterState(standardStateArg);
        });
    }

    /// <summary>
    /// Returns the state the machine's currently in. If called during a state transition, always returns the state
    /// currently being entered or exited.
    /// </summary>
    /// <returns></returns>
    public TState GetState() 
    {
        return currentState;
    }

    /// <summary>
    /// Used to change the <c>StateMachine</c>'s state.
    /// </summary>
    /// <remarks>
    /// Places a new state on the transition queue. If there are currently no state change locks on this machine (see 
    /// <c>StateMachine.LockStateChanges()</c>), it will immediately "dequeue" the transition by:
    /// <list type="number">
    /// <item><description>
    /// Placing a new state change lock on itself
    /// </description></item>
    /// <item><description>
    /// Calling its current state's <c>OnExitState()</c> method
    /// </description></item>
    /// <item><description>
    /// Updating its current state to <c>nextState</c>
    /// </description></item>
    /// <item><description>
    /// Calling its new state's <c>OnEnterState()</c> method
    /// </description></item>
    /// <item><description>
    /// Releasing the state change lock from step 1
    /// </description></item>
    /// </list>
    /// If there is at least one state change lock on this machine, it will hold off on transitioning until the moment the
    /// last lock on it is released, at which point will dequeue all queued transitions in a FILO order.
    /// </remarks>
    /// <param name="nextState">The state to transition into.</param>
    /// /// <exception cref="Exception">
    /// Thrown if called through the state arg factory during construction.
    /// </exception>
    public void QueueStateTransition(TState nextState)
    {
        if(!initialized) 
            throw new Exception("State argument factory tried queueing state transition for the state machine being constructed, this is not allowed!");
        queuedTransitions.Enqueue(nextState);
        TryDequeueTransitions();
    }

    private void TryDequeueTransitions()
    {
        while(transitionLockCount == 0 && queuedTransitions.Count > 0)
        {
            LockStateChanges(() =>
            {
                currentState.OnExitState(standardStateArg);
                currentState = queuedTransitions.Dequeue();
                currentState.OnEnterState(standardStateArg);
            });
        }
    }

    /// <summary>
    /// Places a state change lock on this <c>StateMachine</c>, runs the passed-in delegate, then removes the lock.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A <c>StateMachine</c> can have multiple locks placed on it at once, but an exception will be thrown if the number of locks on
    /// a single <c>StateMachine</c> exceeds <c>uint.MaxValue</c>.
    /// </para>
    /// <para>
    /// To stop the <c>StateMachine</c> from getting stuck in a glitched state, make sure <c><paramref name="doWhileLocked"/></c>
    /// handles all exceptions internally (or that any exceptions that "escape" immediately crash the program).
    /// </para>
    /// </remarks>
    /// <param name="doWhileLocked">
    /// Code to run while this StateMachine is unable to dequeue state transtions.
    /// </param>
    /// <exception cref="Exception">
    /// Thrown when the maximum number of locks on this <c>StateMachine</c> (<c>uint.MaxValue</c>) is exceeded.
    /// </exception>
    protected void LockStateChanges(DoWhileLocked doWhileLocked)
    {
        if(transitionLockCount == uint.MaxValue)
            throw new Exception("State machine already has maximum number of state change locks on it");
        ++transitionLockCount;
        doWhileLocked();
        --transitionLockCount;
        TryDequeueTransitions();
    }
}
