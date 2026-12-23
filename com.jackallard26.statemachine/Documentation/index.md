# About State Machine

Use the State Machine package to program all sorts of behaviors using a lightweight, type-safe, extensible, and organized implementation of the State Machine design pattern. For example, use it to control the player character's movement, an enemy's behavior, or even the state of the game itself.

# Installing State Machine;

To install this package, follow the instructions in the [Package Manager documentation](https://docs.unity3d.com/Packages/com.unity.package-manager-ui@latest/index.html). 

# Using State Machine
## Separation from Unity's ECS (Entity Component System)
<p>

The `StateMachine` and `State` classes provided by this package are not Unity Components you can directly attach to Game Objects, though you can easily make a component with a member `StateMachine` field to achieve similar results.
</p><p>

This is to allow using `StateMachine`s to control things that aren't Game Objects, such as helper classes that themselves compose Components, and to enable/encourage better encapsulation; you can prevent outside scripts from accessing a `StateMachine` field simply by making it `private`, but if state machines were components, potentially any script could access it and make unanticipated modifications to it.
</p>

## State Transitions aren't Bespoke Objects
<p>

Some state machine API and engine tools have you create "transition" objects to decide when a state machine changes state, what state it changes to, and what happens to it during the transition. In this API, any code with a reference to a `StateMachine` can decide what state to change it to and when, and all `State`s have `OnEnterState()` and `OnExitState()` methods to determine what happens to the `StateMachine` as it switches in or out of it.  
</p><p>

This is to prevent ambiguity about what behaviors of the `StateMachine` are/should be implemented by transition vs. state code.
</p><p>

In lieu of a universal abstraction for transitions, you can create your own to account for `State`s with similar transitioning rules. For instance, you can create a global method for checking if the player is pressing the "jump" button, and individual `State`s that can be jumped out of can call that method during their update loop to tell if it's time to exit. Or if you're programming a fighting game where each character has different attacking states but otherwise identical movesets, you can give a `Character` class a `GetAttackState()` method the characters' shared movement states can call to decide what state to transition to when pressing the "attack" button.
</p>

## Restricting What States Machines Can Enter
<p>

This package doesn't natively offer *finite* state machines, per se; any `StateMachine` object can be told to enter any `State` that satisfies its type arguments, and functionally distinct `State`s can even be made at runtime. This is to increase flexibility and streamline adding new states to state machine systems. However, there are reliable ways to prevent `StateMachine`s from entering unwanted `State`s, such as:
</p>

### Using Wrapper Classes
<p>

You could wrap a `StateMachine` in another class whose public methods only ever switch it into approved/hardcoded `State`s, or that validate requested state transitions before passing them to the `StateMachine`. (Of those two, I recommend the former for the benefits of compile-time error checking.) For example, you could create an `Enemy` class that internally runs on a `private StateMachine`, but instead of letting outside scripts control the `StateMachine` directly, forces them to do so through `Damage()`, `Kill()`, and `Aggro()` methods that set the `StateMachine` to an appropriate `State`. Or better yet, add further abstraction by giving the `Enemy` class exclusive control over when to switch to each state.
</p>

### Leveraging the Type System
<p>

`StateMachine`s take two type arguments: `TState`, which controls what subclasses of `State` the machine is allowed to enter, and `TStateFunctionArgument`, which controls what data type the `TState`s expect the machine to pass in for certain methods. You'll get a compile error if you attempt to pass in a `State` that isn't of type `TState<TStateFunctionArgument>` into `StateMachine<TState, TStateFunctionArgument>.QueueStateTransition()`. 
</p><p>

For example, if you have a `StateMachine`-powered player character you want to 100% prevent from entering `State`s meant for enemy characters, you could have the player's states derive from a class `PlayerState<TArgs>`, the enemy states from `EnemyState<TArgs>`, and the player's state machine from `StateMachine<PlayerState, TArgs>`.
</p><p>

You can even combine these strategies, e.g. to guarantee a `StateMachine`'s wrapper class itself doesn't itself place the machine in a `State` of the wrong type.
</p>

## Sending Data to States
<p>

A single `State<TArgs>` instance can have an arbitrary amount of `StateMachine<State, TArgs>`s occupying it and running its callbacks at any given time. To allow the `State` to treat each of its occupying `StateMachine`s uniquely, the `StateMachine`s can pass an argument of type `TArgs` into its callbacks. Since `TArgs` is a generic type argument of `State` and `StateMachine`, you can make it whatever you want (often a custom struct so the machines can pass a wide and easily expandable set of data to the state). The `StateMachine`'s `GetArgumentForStateFunctions()` method can be overridden to determine the value of the argument, and will be called every time a `StateMachine` calls a `State`'s `OnEnterState()` or `OnExitState()` methods. Some general use cases for this functionality include:

* Passing a reference to the `StateMachine` itself into the `State`'s callbacks. If the `StateMachine` is a `private` field in some class, this will give the `State`s the `StateMachine` enters more direct control over it than most scripts, which is often useful. Conversely, you don't *have* to give the state a reference to the machine, thus encapsulating the machine from the states.

* If the `StateMachine` is controlling a `GameObject` fairly directly and you're not too concerned with encapsulation, you can pass a reference to the `GameObject` to give the state easy access to all of its components.

* Movement-focused `State`s will often need a reference to an object that can get and set the velocity of whatever the `StateMachine` is controlling.
</p><p>

When `State`s need data about particular `StateMachines` within them, it's recommended to send that data to the `State` for each callback instead of storing machine-specific data on the `State` object itself. That way, if the `StateMachine` gets in a situation where it should be garbage collected, the `State` won't be left with a reference to the machine stopping that from happening, or memory-wasting data for a `StateMachine` that will never need it.
</p>

## Adding New Callbacks
<p>

The base `State` class only has methods for when a machine enters or exits that state. This is technically all you need to have code that activates, for example, every frame a state machine is in a particular state, since you have the `OnEnterState()` method alter the state of some other object that controls the object's per-frame behavior. 
</p><p>

However, for the sake of code organization, the recommended way to implement this sort of behavior is to place the mid-state behavior code on your state classes themselves (using either class inheritance or interfaces), and then derive the `StateMachine` class to automatically call these `State` methods when appropriate. Being able to make reliable assumptions about what callbacks are available for a `StateMachine`'s current state is a major reason why the `TState` type argument exists.
</p><p>

In addition to callbacks that can modify the `StateMachine` and whatever it controls, you could also give `State` subclasses non-mutating "getter" methods that return information about the state or the machine occupying it. This is useful if systems beyond the scope of the `StateMachine`'s role want abstract information about the state it's in. For instance, states mainly responsible for controlling a character's gameplay state (following the model-view separation principle) could also have a method to get a simple "state id" for the animation (or any other) system to use how it pleases.
</p><p>

Remember that these custom state callbacks don't have to use the `TStateFunctionArgument` type from the base `StateMachine` class as their parameter type (or even have parameters at all). It may be better to introduce a new type argument to the `StateMachine` subclass that uses the custom state callback, or just hardcode the parameter type.
</p>

## Basic Transition Queueing
<p>

Once a `StateMachine` calls a `State a`'s `OnEnterState()` method, it is guaranteed to call and return from `a.OnExitState()` sometime between returning from `a.OnEnterState()` and calling another `State`'s `OnEnterState()` method. This rule is enforced by the transition queueing and locking system. 
</p><p>

Normally, when `stateMachine.QueueStateTransition(stateB)` is called while `stateMachine.GetState() == stateA`, `stateB` is placed in `stateMachine`'s internal "transition queue", but then immediately dequeued by calling `stateA.OnExitState()`, updating `stateMachine`'s current state to `stateB`, and then calling `stateB.OnEnterState()`.
</p><p>

However, if `stateMachine` has any state change locks placed on it, `stateMachine.QueueStateTransition(stateB)` will just place `stateB` in the queue and then return. The queue will then only be emptied once the last state change lock is removed, by exiting and entering one `State` at a time in FILO order. 
</p><p>

Before calling a `State`'s `OnExitState()` method, a `StateMachine` always places a state change lock on itself, and only removes it after returning from the next state's `OnEnterState()` method. When entering its first state during construction, a `StateMachine` also places a lock on itself for the duration of the `OnEnterState()` procedure.
</p><p>

This means that, whenever a `StateMachine` calls `OnEnterState()` through normal means, it will have:
1. at least 1 state change lock placed on itself
2. its current state set to the `State` being entered
</p><p>

Another consequence of this is that, if `StateA.OnEnterState(StateMachine stateMachine)` calls `stateMachine.QueueStateTranstion(new StateB())`, `stateMachine` will always:
1. Wait for `StateA.OnEnterState()` to return.
2. Call `StateA.OnExitState()`.
3. Set its current state to the `new StateB()`.
4. Finally, call `StateB().OnEnterState()`.
</p><p>
    
Calling `QueueStateTransition()` from `OnEnterState()` can be used to prevent the `StateMachine` from making any more callbacks to a state it's not supposed to be in, given the situation. For instance, an `Idle` state can check to see if the state machine is touching the ground during entrance, and if not, tell it to queue a transition to a `Falling` state before a single frame passes. This is not a recommended strategy for getting `StateMachine`s out of `State`s they're _never_ supposed to be in, however. Best to stop the `StateMachine` from entering those states in the first place.
</p><p>

Calling `QueueStateTransition(state1)` during `OnExitState()` will cause the state transition (let's say to `state0`) that initially triggered `OnExitState()` to be "quasi-overridden" by a transition to `state1`, due to the `state1` transition being queued to occur immediately after the state machine finishes entering `state0`.
</p>

## Custom State Machine Locking
<p>

You can use state change locks in your own `StateMachine` subclasses through the `protected void StateMachine.LockStateChanges()` method. The main intended use for this is to prevent a state machine from trying to change states while in the middle of a custom state callback, as having one state's callback continue after the `QueueStateTransition()` call while the state machine is supposed to be in another state can cause confusing bugs.
</p><p>

`LockStateChanges()` takes a zero-argument delegate of return type `void` that the method will execute immediately after applying the lock and immediately before removing it. For an example of calling this method using a lambda expression, see this excerpt from the state transition code:
```c#
LockStateChanges(() =>
{
    currentState.OnExitState(GetArgumentForStateFunctions());
    currentState = queuedTransitions.Dequeue();
    currentState.OnEnterState(GetArgumentForStateFunctions());
});
```
If, after removing the lock, there are zero remaining locks on the state machine, `LockStateChanges()` will also automatically dequeue any queued state transitions.
</p>

# Technical details
## Requirements

This version of State Machine is compatible with the following versions of the Unity Editor:

* 2018.1 and later (recommended)

## Document revision history

|Date|Reason|
|---|---|
|Oct 13, 2026|Document created. Matches package version 0.1.0|