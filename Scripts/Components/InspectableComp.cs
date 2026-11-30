using Godot;


public partial class InspectableComp : Node {
    [Export] public string title = "Placeholder Title";
    [Export(PropertyHint.MultilineText)] public string description = "Placeholder Description";
}
