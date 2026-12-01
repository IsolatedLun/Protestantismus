using Godot;

public partial class TeleportComp : Node {
    SignalBus signalBus;

    [Export] Node3D point;


    public override void _Ready() => signalBus = this.GetNode<SignalBus>(Consts.Paths.SIGNAL_BUS);
    void DoInteract() => signalBus.EmitSignal(SignalBus.SignalName.Teleport, point);
}
