using Godot;

public partial class Crosshair : Node2D {
    SignalBus signalBus;

    [Export] Color inactiveColor = Colors.WhiteSmoke;
    [Export] Color activeColor = Colors.Yellow;
    [Export] float radius = 4f;

    bool mIsActive = false;

    public override void _Ready() {
        signalBus = this.GetNode<SignalBus>(Consts.Paths.SIGNAL_BUS);

        signalBus.InteractEnter += (_) => mIsActive = true;
        signalBus.InteractExit += (_) => mIsActive = false;
    }

    public override void _Draw() {
        Vector2 center = this.GetViewportRect().GetCenter();

        Color currColor = mIsActive ? activeColor : inactiveColor;
        this.DrawCircle(center, radius, currColor, filled: false, width: Mathf.Pi / 3.25f);
        if(mIsActive)
            this.DrawCircle(center, radius / 2, currColor, filled: true);
    }

    public override void _PhysicsProcess(double _) => this.QueueRedraw();
}
