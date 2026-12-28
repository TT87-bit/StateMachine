using System;
using System.Collections.Generic;

/// <summary>
/// Represents a state machine that, at any given moment, is in a specific state of type
/// <c><typeparamref name="TState"/></c>.
/// </summary>
/// <remarks>
/// <para>
/// <c>StateMachine</c>s never enter states until they're fully done entering and exiting their previous state. If told to enter a 
/// new state (through <c>QueueStateTransition()</c>) while in the middle of transitioning (e.g. due to a state calling 
/// <c>QueueStateTransition()</c> in its <c>Enter()</c> method), it will place the transition in a queue to perform once 
/// it's ready. <c>LockStateChanges()</c> can also be used to delay transitions.
/// </para>
/// <para>
/// When constructed, a <c>private readonly</c> field called <c>stateFactoryArg</c> will be set.
/// When the state machine needs to construct a new <c>State</c> to enter, <c>stateFactoryArg</c> will be passed as an argument
/// for the factory method in order to provide the new <c>State</c> some information about the <c>StateMachine</c> that will be
/// calling its methods.
/// </para>
/// </remarks>
/// <typeparam name="TState">The type of state this machine can be in.</typeparam>
/// <typeparam name="TStateFactoryInput"><c>stateFactoryArg</c>'s type.
/// </typeparam>
public abstract class StateMachine<TState, TStateFactoryInput> where TState: State
{
    /// <summary>
    /// Constructs a new <c><typeparamref name="TState"/></c> using <c>input</c> to "bind" it to the <c>StateMachine</c>'s data.
    /// Placed into the state machine's transition queue after passing it into <c>QueueStateTransition()</c>, then dequeued and called 
    /// just before the machine calls <c>CurrentState.Exit()</c>.
    /// </summary>
    /// <param name="input">An object passed from the <c>StateMachine</c> that will enter the returned state. Contains at least 
    /// some of the data the machine controls/has access to.</param>
    /// <returns>The state object the state machine will enter.</returns>
    public delegate TState StateFactory(TStateFactoryInput input);

    /// <summary>
    /// The state the machine is currently in.
    /// </summary>
    /// <remarks>
    /// <para>
    /// While inside a state's <c>Enter()</c> method, this value will be the state being entered.
    /// </para>
    /// <para>
    /// While inside a state's <c>Exit()</c> method, this value will be the state that will be entered once the exit method finsishes.
    /// That way, a state can have different exit behavior based on the state being entered next, assuming it's given some means of
    /// accessing that information.
    /// </para>
    /// <para>
    /// This property was made <c>protected</c> primarily to allow custom state callbacks to be called by <c>StateMachine</c> 
    /// subclasses. If <c>State</c>s or external systems need information about a 
    /// <c>StateMachine</c> subclass instance's 
    /// current state, you could add a public accessor to expose this property, though it may be a better idea to add some layer of 
    /// abstraction so those systems don't have to adapt to changes in how labor is divied across different states, to
    /// ensure that no other objects have a reference to this <c><typeparamref name="TState"/></c> instance, etc.
    /// </para>
    /// </remarks>
    protected TState CurrentState {get; private set;}
    private readonly Queue<StateFactory> queuedTransitions = new();
    protected delegate void DoWhileLocked();

    /// <summary>
    /// Used to initialize <c>stateFactoryArg</c> while the state machine is itself being constructed.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The state machine being constructed is provided as an argument in case <c>stateFactoryArg</c> is supposed
    /// to contain a reference to the <c>StateMachine</c> in question. 
    /// </para><para>
    /// Queueing state transitions on <c>newStateMachine</c> through this delegate is not allowed.
    /// </para><para>
    /// When this is called normally, <c>newStateMachine.CurrentState</c> will be the state <c>newStateMachine</c> is about
    /// to enter as its first state, and <c>stateFactoryArg</c> will obviously be null.
    /// </para>
    /// </remarks>
    /// <param name="newStateMachine">The state machine being constructed.</param>
    /// <returns>The object to permanently serve as <c>stateFactoryArg</c>.</returns>
    public delegate TStateFactoryInput 
    InitStateFactoryArg(StateMachine<TState, TStateFactoryInput> newStateMachine);

    /// <summary>
    /// The state machine will pass this into all calls to 
    /// <c>StateFactory(<typeparamref name="TStateFactoryInput"/> input)</c>. At its discretion, the factory will then give
    /// at least parts of this data to the newly-constructed <c>State</c> to give it the information it needs about this state
    /// machine and what it controls.
    /// </summary>
    private readonly TStateFactoryInput stateFactoryArg;
    private readonly bool initialized = false;
    private uint transitionLockCount = 0;

    /// <summary>
    /// Constructs the <c><typeparamref name="TStateFactoryInput"/></c> the new <c>StateMachine</c> will pass into 
    /// state factories when changing states,
    /// then enters <c>initialState</c>.
    /// See the documentation for <c>InitStateFactoryArg()</c> for more info.
    /// </summary>
    /// <param name="firstStateFactory">Constructs the state the new state machine will start out in. Should not attempt to
    /// queue state transitions on the argument state machine.</param>
    /// <param name="initStateFactoryArg">Initializes the argument to pass into <c>firstStateFactory</c> and all later state
    /// factories used by this state machine.</param>
    /// <seealso cref="StateFunctionArgFactory"/>
    public StateMachine(StateFactory firstStateFactory, InitStateFactoryArg initStateFactoryArg)
    {
        stateFactoryArg = initStateFactoryArg(this);
        CurrentState = firstStateFactory(stateFactoryArg);
        initialized = true;
        LockStateChanges(() =>
        {
            firstStateFactory(stateFactoryArg);
        });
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
    /// Setting a local field <c>previousState = CurrentState</c>
    /// </description></item>
    /// <item><description>
    /// Setting <c>CurrentState = nextStateFactory(stateFactoryArg)</c>
    /// </description></item>
    /// <item><description>
    /// Calling <c>previousState.Exit()</c>
    /// </description></item>
    /// <item><description>
    /// Calling <c>CurrentState.Enter()</c>
    /// </description></item>
    /// <item><description>
    /// Releasing the state change lock from step 1
    /// </description></item>
    /// </list>
    /// If there is at least one state change lock on this machine, it will hold off on transitioning until the moment the
    /// last lock on it is released, at which point will dequeue all queued transitions in a FILO order.
    /// </remarks>
    /// <param name="nextState">Constructs the state to transition into.</param>
    /// /// <exception cref="Exception">
    /// Thrown if called through the state arg factory during construction.
    /// </exception>
    public void QueueStateTransition(StateFactory nextStateFactory)
    {
        if(!initialized) 
            throw new Exception("State argument factory tried queueing state transition for the state machine being constructed, this is not allowed!");

        queuedTransitions.Enqueue(nextStateFactory);
        TryDequeueTransitions();
    }

    private void TryDequeueTransitions()
    {
        while(transitionLockCount == 0 && queuedTransitions.Count > 0)
        {
            LockStateChanges(() =>
            {
                TState previousState = CurrentState;
                CurrentState = queuedTransitions.Dequeue()(stateFactoryArg);
                CurrentState.AlreadyAssignedCheck();
                previousState.Exit();
                CurrentState.Enter();
            });
        }
    }

    /// <summary>
    /// Places a state change lock on this <c>StateMachine</c>, runs the passed-in delegate, then removes the lock.
    /// If <c>QueueStateTransition(nextStateFactory)</c> is called while there is at least one state change lock on the state machine,
    /// <c>nextStateFactory</c> will be placed in a queue, and the the corresponding transition will be carried out as soon as all
    /// state change locks are released and all earlier transitions placed in the queue have been performed.
    /// </summary>
    /// <remarks>
    /// <para>
    /// An exception will be thrown if the number of locks on
    /// a single <c>StateMachine</c> exceeds <c>uint.MaxValue</c>.
    /// </para>
    /// <para>
    /// To stop the <c>StateMachine</c> from getting stuck in a glitched state, make sure <c><paramref name="doWhileLocked"/></c>
    /// handles all exceptions internally (or that any exceptions that "escape" immediately crash the program).
    /// </para>
    /// </remarks>
    /// <param name="doWhileLocked">
    /// Code to run while this <c>StateMachine</c> is unable to dequeue state transtions.
    /// </param>
    /// <exception cref="Exception">
    /// Thrown when the maximum number of locks on this <c>StateMachine</c> (<c>uint.MaxValue</c>) is exceeded.
    /// </exception>
    protected void LockStateChanges(DoWhileLocked doWhileLocked)
    {
        IncrementTransitionLocks();
        doWhileLocked();
    }

    private void IncrementTransitionLocks()
    {
        if(transitionLockCount == uint.MaxValue)
            throw new Exception("State machine already has maximum number of state change locks on it");
        ++transitionLockCount;
    }

    private void DecrementTransitionLocks()
    {
        --transitionLockCount;
        TryDequeueTransitions();
    }

    public bool StateIs<TestType>() {return CurrentState is TestType;}

#region State Callback Runners
    public bool TryRunVoidStateCallback<TCallback, TInput>(TInput input)
    where TCallback: VoidStateCallback<TInput>
    {
        if(CurrentState is IDefinesVoidStateCallback<TCallback, TInput> castedState)
        {
            LockStateChanges(()=>{castedState.Callback(input);});
        }
        return false;
    }

    public void RunVoidStateCallback<TCallbackRunState, TCallback, TInput>(TInput input)
    where TCallback: VoidStateCallback<TInput>
    where TCallbackRunState: TState, IDefinesVoidStateCallback<TCallback, TInput>
    {
        TryRunVoidStateCallback<TCallback, TInput>(input);
    }

    public bool TryRunStateCallback<TCallback>()
    where TCallback: StateCallback
    {
        if(CurrentState is IDefinesStateCallback<TCallback> castedState)
        {
            LockStateChanges(()=>{castedState.Callback();});
        }
        return false;
    }

    public void RunStateCallback<TCallbackRunState, TCallback>()
    where TCallback: StateCallback
    where TCallbackRunState: TState, IDefinesStateCallback<TCallback>
    {
        TryRunStateCallback<TCallback>();
    }

    #nullable enable
    public bool TryRunStateCallback<TCallback, TOutput>(out TOutput? output)
    where TCallback: StateCallback<TOutput>
    {
        output = default;
        if(CurrentState is IDefinesStateCallback<TCallback, TOutput> castedState)
        {
            IncrementTransitionLocks();
            output = castedState.Callback();
            DecrementTransitionLocks();
            return true;
        }
        return false;
    }

    public TOutput RunStateCallback<TCallbackRunState, TCallback, TOutput>()
    where TCallback: StateCallback<TOutput>
    where TCallbackRunState: TState, IDefinesStateCallback<TCallback, TOutput>
    {
        if(TryRunStateCallback<TCallback, TOutput>(out TOutput? output) && output is TOutput castedOutput)
            return castedOutput;
        else
            throw new Exception("Try state callback run function set output to null despite TState defining the callback");
    }

    public bool TryRunStateCallback<TCallback, TInput, TOutput>(TInput input, out TOutput? output)
    where TCallback: StateCallback<TInput, TOutput>
    {
        output = default;
        if(CurrentState is IDefinesStateCallback<TCallback, TInput, TOutput> castedState)
        {
            IncrementTransitionLocks();
            output = castedState.Callback(input);
            DecrementTransitionLocks();
            return true;
        }
        return false;
    }

    public TOutput RunStateCallback<TCallbackRunState, TCallback, TInput, TOutput>(TInput input)
    where TCallback: StateCallback<TInput, TOutput>
    where TCallbackRunState: TState, IDefinesStateCallback<TCallback, TInput, TOutput>
    {
        if(TryRunStateCallback<TCallback, TInput, TOutput>(input, out TOutput? output) && output is TOutput castedOutput)
            return castedOutput;
        else
            throw new Exception("Try state callback run function set output to null despite TState defining the callback");
    }
#endregion
}