using Unity.Mathematics;
using UnityEngine;

public class TestPlayerWalkState : TestPlayerState, IDefinesVoidStateCallback<StateFixedUpdateCallback>
{
    Vector2 directionInput = TestPlayerInputGetter.DirectionalInput();

    protected override void Enter()
    {
        ShouldStopCheck();
    }

    public void RunCallback()
    {
        directionInput = TestPlayerInputGetter.DirectionalInput();
        
        if(ShouldStopCheck()) return;
        else if(Vector2.Angle(directionInput, Controller.Direction) > Controller.maxSkidlessTurnAngle)
        {
            Controller.GetStateMachine().QueueStateTransition(BasicFactory<TestPlayerSkidState>);
        }
        else
        {
            float speed = Controller.Rigidbody.linearVelocity.magnitude;
            if(speed < Controller.movementSpeed)
            {
                speed += Controller.walkingAcceleration * Time.fixedDeltaTime;
                speed = math.min(Controller.movementSpeed, speed);
            }
            else if(speed > Controller.movementSpeed)
            {
                speed -= Controller.overSpeedLimitDeceleration * Time.fixedDeltaTime;
                speed = math.max(Controller.movementSpeed, speed);
            }
            speed = math.max(0, speed);

            float angleDiff = Vector2.SignedAngle(Controller.Direction, directionInput);
            float rotationThisFrame = math.min(math.abs(angleDiff), Controller.turnSpeed * Time.fixedDeltaTime) 
            * math.sign(angleDiff);

            Controller.Direction = Quaternion.Euler(0, 0, rotationThisFrame) * Controller.Direction;
            Controller.Rigidbody.linearVelocity = Controller.Direction * speed;
        }
    }

    private bool ShouldStopCheck()
    {
        if(directionInput == Vector2.zero)
        {
            Controller.GetStateMachine().QueueStateTransition(BasicFactory<TestPlayerIdleState>);
            return true;
        }
        return false;
    }
}
