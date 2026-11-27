using Godot;

public partial class SignalBus : Node {
    public SignalBus Inst;

    public override void _Ready() {
        if(Inst == null) Inst = this;
        else this.QueueFree();
    }

    [Signal] public delegate void InteractEnterEventHandler(Node3D parent);
    [Signal] public delegate void InteractExitEventHandler(Node3D parent);
}
