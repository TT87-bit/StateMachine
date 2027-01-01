using Unity.Mathematics;
using UnityEngine;

public class TestPlayerSkidState : TestPlayerState, IDefinesVoidStateCallback<StateFixedUpdateCallback>
{
    public void RunCallback()
    {
        Controller.Direction = TestPlayerInputGetter.DirectionalInput();
        Vector2 velocity = Controller.Rigidbody.linearVelocity;
        float speed = velocity.magnitude;
        if(speed < Controller.minSkidSpeedBeforeStop)
        {
            Controller.GetStateMachine().QueueStateTransition(BasicFactory<TestPlayerIdleState>);
        }
        else
        {
            speed -= Controller.skidDeceleration * Time.fixedDeltaTime;
            speed = math.max(0, speed);
            Controller.Rigidbody.linearVelocity = velocity.normalized * speed;
        }
    }
}
