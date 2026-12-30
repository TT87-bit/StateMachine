using System.Reflection.Metadata.Ecma335;
using UnityEngine;

public class TestPlayerController : StateMachineMB<TestPlayerStateMachine, TestPlayerState, TestPlayerController>
{
    protected override TestPlayerStateMachine CreateStateMachine()
    {
        return new(TestPlayerState.BasicFactory<TestPlayerIdleState>, this);
    }
}
