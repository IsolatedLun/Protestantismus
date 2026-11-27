using Godot;

public partial class Interactor: RayCast3D {
	SignalBus signalBus;
	InteractComp _lastComp;

	public override void _Ready() => signalBus = this.GetNode<SignalBus>(Consts.Paths.SIGNAL_BUS);

	public override void _Process(double dt) {
		InteractComp comp = (this.GetCollider() as Node)?.GetNodeOrNull<InteractComp>("InteractComp");
		if(comp != null && (Input.IsActionJustPressed(Consts.InputMap.Interact) || (comp.InteractOnHover && _lastComp != comp)))
			comp.Interact();

		if(comp != null && comp != _lastComp) {
			_lastComp = comp;
			signalBus.EmitSignal(SignalBus.SignalName.InteractEnter, comp.GetParent<Node3D>());
		} else if(comp == null && _lastComp != null) {
			signalBus.EmitSignal(SignalBus.SignalName.InteractExit, _lastComp.GetParent<Node3D>());
			_lastComp = null;
		}
	}
}
