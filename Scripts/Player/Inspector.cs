using Godot;

public partial class Inspector : MarginContainer {
	SignalBus signalBus;

	VBoxContainer nContainer;
	Label nTitle;
	Label nDescription;

	public override void _Ready() {
		signalBus = this.GetNode<SignalBus>(Consts.Paths.SIGNAL_BUS);
		nContainer = this.GetNode<VBoxContainer>("%Container");
		nTitle = this.GetNode<Label>("%Title");
		nDescription = this.GetNode<Label>("%Description");

		nContainer.Visible = false;
		signalBus.InteractEnter += HandleInteractEnter;
		signalBus.InteractExit += (_) => nContainer.Visible = false;
	}

	// ----------------
	// ----------------

	void HandleInteractEnter(Node3D p) {
		InspectableComp comp = p.GetNodeOrNull<InspectableComp>("InspectableComp");
		if(comp != null) {
			nTitle.Text = comp.title;
			nDescription.Text = comp.description;
			nContainer.Visible = true;
		}
	}
}
