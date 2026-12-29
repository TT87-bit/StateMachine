using UnityEngine;

public class TestPlayerStateMachine : MBLikeStateMachine<TestPlayerState, TestPlayerController>
{
    public TestPlayerStateMachine(StateFactory firstStateFactory, TestPlayerController stateFactoryArg) : 
    base(firstStateFactory, stateFactoryArg) {}
}
