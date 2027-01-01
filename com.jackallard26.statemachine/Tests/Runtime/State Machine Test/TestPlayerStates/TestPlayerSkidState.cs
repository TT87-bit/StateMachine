using UnityEngine;

public class TestPlayerSkidState : TestPlayerState, IDefinesVoidStateCallback<StateFixedUpdateCallback>
{
    public void RunCallback()
    {
        Vector2 directionInput = TestPlayerInputGetter.DirectionalInput();
        if(directionInput == Vector2.zero)
        {
            Controller.GetStateMachine().QueueStateTransition(BasicFactory<TestPlayerIdleState>);
            return;
        }

        Controller.Direction = directionInput;
        float speed = Controller.Speed;
        speed -= Controller.skidDeceleration * Time.fixedDeltaTime;
        Controller.Velocity = Controller.Velocity.normalized * speed;
        if(speed < Controller.minSkidSpeedBeforeStop)
        {
            Controller.Velocity = Vector2.zero;
            Controller.GetStateMachine().QueueStateTransition(BasicFactory<TestPlayerIdleState>);
        }
        else if(Vector2.Angle(directionInput, Controller.Velocity) <= Controller.maxSkidlessTurnAngle)
        {
            Controller.GetStateMachine().QueueStateTransition(BasicFactory<TestPlayerWalkState>);
        }
    }
}
