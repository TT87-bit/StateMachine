using System.Diagnostics;
using System.Runtime.CompilerServices;

public abstract class StateCallback<TInput, TOutput> {}
public abstract class StateCallback<TOutput> {}
public abstract class VoidStateCallback<TInput> {}
public abstract class StateCallback {}

public interface IDefinesStateCallback<TCallback, TInput, TOutput> where TCallback: StateCallback<TInput, TOutput>
{
    public TOutput Callback(TInput input);
}

public interface IDefinesStateCallback<TCallback, TOutput> where TCallback: StateCallback<TOutput>
{
    public TOutput Callback();
}

public interface IDefinesVoidStateCallback<TCallback, TInput> where TCallback: VoidStateCallback<TInput>
{
    public void Callback(TInput input);
}

public interface IDefinesStateCallback<TCallback> where TCallback: StateCallback
{
    public void Callback();
}