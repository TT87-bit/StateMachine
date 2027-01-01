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
            Vector2 velocity = Controller.Rigidbody.linearVelocity;
            float speed = velocity.magnitude; 
            speed -= Controller.idleDeceleration * Time.fixedDeltaTime;
            speed = math.max(0, speed);
            Controller.Rigidbody.linearVelocity = velocity.normalized * speed;
        }
    }

    private bool ShouldWalkCheck()
    {
        if(directionInput != Vector2.zero)
        {
            Controller.Direction = directionInput;
            Controller.GetStateMachine().QueueStateTransition(BasicFactory<TestPlayerWalkState>);
            return true;
        }
        return false;
    }
}
