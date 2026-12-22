using FishNet.Object;
using FishNet.Object.Prediction;
using FishNet.Transporting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{
    public struct MoveData : IReplicateData
    {
        public float X;
        public bool Jump;
        private uint _tick;
        public void Dispose() { }
        public uint GetTick() => _tick;
        public void SetTick(uint value) => _tick = value;
    }

    public struct StateData : IReconcileData
    {
        public PredictionRigidbody2D Body;
        public float Coyote, Buffer;
        private uint _tick;
        public void Dispose() { }
        public uint GetTick() => _tick;
        public void SetTick(uint value) => _tick = value;
    }

    public float speed = 5f, jumpForce = 8f;
    public float coyoteTime = 0.1f, jumpBufferTime = 0.1f;

    private readonly PredictionRigidbody2D body = new();
    private readonly RaycastHit2D[] hits = new RaycastHit2D[4];
    private Rigidbody2D rb;
    private float coyote, buffer;
    private bool jumpPressed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        body.Initialize(rb);
    }

    public override void OnStartNetwork()
    {
        TimeManager.OnTick += OnTick;
        TimeManager.OnPostTick += OnPostTick;
    }

    public override void OnStopNetwork()
    {
        TimeManager.OnTick -= OnTick;
        TimeManager.OnPostTick -= OnPostTick;
    }

    private void Update()
    {
        if (!IsOwner || Keyboard.current == null) return;
        var k = Keyboard.current;
        var up = IsServerStarted ? k.wKey : k.upArrowKey;
        if (up.wasPressedThisFrame) jumpPressed = true; // held until next tick
    }

    private void OnTick()
    {
        MoveData data = default;
        if (IsOwner && Keyboard.current != null)
        {
            var k = Keyboard.current;
            var left = IsServerStarted ? k.aKey : k.leftArrowKey;
            var right = IsServerStarted ? k.dKey : k.rightArrowKey;
            data.X = (right.isPressed ? 1 : 0) - (left.isPressed ? 1 : 0);
            data.Jump = jumpPressed;
            jumpPressed = false;
        }
        Move(data);
    }

    [Replicate]
    private void Move(MoveData data, ReplicateState state = ReplicateState.Invalid,
                      Channel channel = Channel.Unreliable)
    {
        // No input yet for this remote player: let physics carry on
        if (!IsServerStarted && !IsOwner && !state.ContainsCreated()) return;

        float dt = (float)TimeManager.TickDelta;
        var ground = new ContactFilter2D { useTriggers = false };
        ground.SetNormalAngle(45f, 135f);
        bool grounded = rb.Cast(Vector2.down, ground, hits, 0.05f) > 0
                        && rb.linearVelocity.y <= 0.1f;

        coyote = grounded ? coyoteTime : coyote - dt;
        buffer = data.Jump ? jumpBufferTime : buffer - dt;

        float y = rb.linearVelocity.y;
        if (buffer > 0f && coyote > 0f)
        {
            y = jumpForce;
            buffer = coyote = 0f;
        }

        body.Velocity(new Vector2(data.X * speed, y));
        body.Simulate();
    }

    private void OnPostTick() => CreateReconcile();

    public override void CreateReconcile()
    {
        Correct(new StateData { Body = body, Coyote = coyote, Buffer = buffer });
    }

    [Reconcile]
    private void Correct(StateData data, Channel channel = Channel.Unreliable)
    {
        coyote = data.Coyote;
        buffer = data.Buffer;
        body.Reconcile(data.Body);
    }
}