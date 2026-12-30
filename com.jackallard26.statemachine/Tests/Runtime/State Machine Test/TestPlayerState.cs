using UnityEngine;

public abstract class TestPlayerState: State
{
    protected TestPlayerController Controller {get; private set;}
    public static TState BasicFactory<TState>(TestPlayerController controller)
    where TState: TestPlayerState, new()
    {
        TState output = new()
        {
            Controller = controller
        };
        return output;
    }
}