using Godot;

public partial class InteractComp : Node {
    [Export] public bool InteractOnHover { get; protected set; } = false;
    [Signal] public delegate void DoInteractEventHandler();

    public void Interact() => this.EmitSignal(SignalName.DoInteract);
}
