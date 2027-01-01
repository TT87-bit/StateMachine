using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class TestPlayerController : StateMachineMB<TestPlayerStateMachine, TestPlayerState, TestPlayerController>
{
    public Vector2 Direction
    {
        get
        {
            return transform.up;
        }
        set
        {
            transform.up = value;
        }
    }
    private Rigidbody2D Rigidbody {get; set;}
    public Vector2 Velocity
    {
        get
        {
            return Rigidbody.linearVelocity;
        }
        set
        {
            Rigidbody.linearVelocity = value;
        }
    }
    public float Speed {get{return Velocity.magnitude;}}

    [Header("Idling")]
    [Min(0)] public float idleDeceleration = 4;

    [Header("Walking")]
    [Min(0)] public float walkingAcceleration = 20;
    [Min(0)] public float movementSpeed = 4.5f;
    [Min(0)] public float overSpeedLimitDeceleration = 20;
    [Min(0)] public float turnSpeed = 120;

    [Header("Skidding")]
    [Min(0)] public float maxSkidlessTurnAngle = 120;
    [Min(0)] public float skidDeceleration = 10;
    [Min(0)] public float minSkidSpeedBeforeStop = 2;

    internal void SetStateMachine(TestPlayerStateMachine stateMachine)
    {
        StateMachine = stateMachine;
    }

    internal TestPlayerStateMachine GetStateMachine()
    {
        return StateMachine;
    }

    protected override TestPlayerStateMachine CreateStateMachine()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        return new TestPlayerStateMachine(TestPlayerState.BasicFactory<TestPlayerIdleState>, this);
    }
}
