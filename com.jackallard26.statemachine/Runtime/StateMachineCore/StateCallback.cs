using System.Diagnostics;
using System.Runtime.CompilerServices;

public abstract class StateCallback<TInput, TOutput> {}
public abstract class StateCallback<TOutput> {}
public abstract class VoidStateCallback<TInput> {}
public abstract class VoidStateCallback {}

public interface IDefinesStateCallback<TCallback, TInput, TOutput> where TCallback: StateCallback<TInput, TOutput>
{
    public TOutput RunCallback(TInput input);
}

public interface IDefinesStateCallback<TCallback, TOutput> where TCallback: StateCallback<TOutput>
{
    public TOutput RunCallback();
}

public interface IDefinesVoidStateCallback<TCallback, TInput> where TCallback: VoidStateCallback<TInput>
{
    public void RunCallback(TInput input);
}

public interface IDefinesVoidStateCallback<TCallback> where TCallback: VoidStateCallback
{
    public void RunCallback();
}