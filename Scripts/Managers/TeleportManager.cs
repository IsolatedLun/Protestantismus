using Godot;

public partial class TeleportManager : Node {
    GameAuto gameAuto;
    SignalBus signalBus;

    Vector3 lastPoint;

    public override void _UnhandledKeyInput(InputEvent @ev) {
        if(@ev.IsActionPressed(Consts.InputMap.TeleportBack)) {
            gameAuto.Player.GlobalPosition = lastPoint;
            gameAuto.Player.CanFly = false;
        }
    }

    public override void _Ready() {
        gameAuto = this.GetNode<GameAuto>(Consts.Paths.GAME_AUTO);
        signalBus = this.GetNode<SignalBus>(Consts.Paths.SIGNAL_BUS);

        signalBus.Teleport += HandleTeleport;
    }

    // ----------------
    // ----------------

    void HandleTeleport(Node3D p) {
        lastPoint = gameAuto.Player.GlobalPosition;
        gameAuto.Player.GlobalPosition = p.GlobalPosition;
        gameAuto.Player.CanFly = true;
    }
}
