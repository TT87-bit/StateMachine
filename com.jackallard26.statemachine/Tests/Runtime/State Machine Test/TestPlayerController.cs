using System.Reflection.Metadata.Ecma335;
using UnityEngine;

public class TestPlayerController : StateMachineMB<TestPlayerStateMachine, TestPlayerState, TestPlayerController>
{
    internal void SetStateMachine(TestPlayerStateMachine stateMachine)
    {
        StateMachine = stateMachine;
    }

    protected override TestPlayerStateMachine CreateStateMachine()
    {
        return new TestPlayerStateMachine(TestPlayerState.BasicFactory<TestPlayerIdleState>, this);
    }
}
