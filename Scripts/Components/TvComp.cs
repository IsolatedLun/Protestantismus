using Godot;

public partial class TvComp() : Node {
    [Export] VideoStreamPlayer player;

    public override void _Ready() {
        player.Play();
        player.SpeedScale = 0f;
    }

    private void DoInteract() => player.SpeedScale = player.SpeedScale == 0 ? 1 : 0;
}
