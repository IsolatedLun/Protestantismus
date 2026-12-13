using Godot;

public partial class Controller : CharacterBody3D {
    GameAuto gameAuto;

    [Export] float mouseSens = 0.16f;
    [Export] float walkSpeed = 3f;
    [Export] float flightSpeed = 12f;
    [Export] float sprintSpeed = 6f;
    [Export] float flightVerticalSpeed = 0.45f;
    [Export] float fallScale = 2.4f;
    [Export] float terminalVelocityY = -12f;
    [Export] Vector2 zoomBounds = new(30, 75);
    [Export] float zoomScale = 1.2f;

    [Export] public bool CanFly = false;

    Marker3D nHead;
    Camera3D nCam;

    float mCurrSpeed;

    public override void _UnhandledInput(InputEvent @ev) {
        if(@ev is InputEventMouseMotion motion)
            MouseLook(motion.Relative);

        if(@ev.IsActionPressed(Consts.InputMap.MouseWheelUp))
            MouseZoom(-1);
        else if(@ev.IsActionPressed(Consts.InputMap.MouseWheelDown))
            MouseZoom(1);
        else if(@ev.IsActionPressed(Consts.InputMap.MouseMiddle))
            nCam.Fov = 75;
    }

    public override void _Ready() {
        gameAuto = this.GetNode<GameAuto>(Consts.Paths.GAME_AUTO);
        nHead = this.GetNode<Marker3D>("%Head");
        nCam = this.GetNode<Camera3D>("%Cam");

        gameAuto.Player = this;
    }

    public override void _Process(double dt) {
        Movement();
        this.MoveAndSlide();
    }

    public override void _PhysicsProcess(double dt) => Gravity(dt);

    // ----------------
    // ----------------

    void MouseLook(Vector2 motion) {
        motion *= Mathf.DegToRad(-mouseSens);

        this.RotateY(motion.X);
        nHead.Rotation = nHead.Rotation with {
            X = Mathf.Clamp(nHead.Rotation.X + motion.Y, Mathf.DegToRad(-90), Mathf.DegToRad(90))
        };
    }

    void MouseZoom(int amount) {
        nCam.Fov = Mathf.Clamp(nCam.Fov + amount * zoomScale, zoomBounds.X, zoomBounds.Y);
    }

    void Movement() {
        Vector2 inpt = Input.GetVector(
            Consts.InputMap.Left,
            Consts.InputMap.Right,
            Consts.InputMap.Forward,
            Consts.InputMap.Backward
        );

        if(CanFly && Input.IsActionPressed(Consts.InputMap.FlyUp))
            this.Position = this.Position with { Y = this.Position.Y + flightVerticalSpeed };
        else if(CanFly && Input.IsActionPressed(Consts.InputMap.FlyDown))
            this.Position = this.Position with { Y = this.Position.Y - flightVerticalSpeed };

        mCurrSpeed = (Input.IsActionPressed(Consts.InputMap.Sprint) ? sprintSpeed : walkSpeed) * inpt.Length();
        if(!this.IsOnFloor())
            mCurrSpeed += flightSpeed;

        Vector3 dir = (this.GlobalBasis * new Vector3(inpt.X, 0, inpt.Y)).Normalized() * mCurrSpeed;
        this.Velocity = new(dir.X, this.Velocity.Y, dir.Z);
    }

    void Gravity(double dt) {
        // if(this.IsOnFloor()) return;

        // float fallSpeed = this.Velocity.Y + Consts.GRAVITY * fallScale * (float)dt;
        // this.Velocity = this.Velocity with { Y = Mathf.Max(fallSpeed, terminalVelocityY) };
    }
}
