using Unity.Mathematics;
using UnityEngine;

public class TestPlayerIdleState : TestPlayerState, IDefinesVoidStateCallback<StateFixedUpdateCallback>
{
    Vector2 directionInput = TestPlayerInputGetter.DirectionalInput();
    protected override void Enter()
    {
        ShouldWalkCheck();
    }

    public void RunCallback()
    {
        directionInput = TestPlayerInputGetter.DirectionalInput();
        if(!ShouldWalkCheck())
        {
            float speed = Controller.Speed; 
            speed -= Controller.idleDeceleration * Time.fixedDeltaTime;
            speed = math.max(0, speed);
            Controller.Velocity = Controller.Velocity.normalized * speed;
        }
    }

    private bool ShouldWalkCheck()
    {
        if(directionInput != Vector2.zero)
        {
            if(Controller.Speed < Controller.minSkidSpeedBeforeStop)
                Controller.Direction = directionInput;
            Controller.GetStateMachine().QueueStateTransition(BasicFactory<TestPlayerWalkState>);
            return true;
        }
        return false;
    }
}
