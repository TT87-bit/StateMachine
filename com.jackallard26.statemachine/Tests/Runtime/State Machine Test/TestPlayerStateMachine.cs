using UnityEngine;

public class TestPlayerStateMachine : MBLikeStateMachine<TestPlayerState, TestPlayerController>
{
    public TestPlayerStateMachine(StateFactory firstStateFactory, TestPlayerController stateFactoryArg): 
    base(firstStateFactory, stateFactoryArg) {}

    protected override void FinalizeStateFactoryArg(TestPlayerController factoryArg)
    {
        factoryArg.SetStateMachine(this);
    }
}
