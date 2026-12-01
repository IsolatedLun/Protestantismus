using Godot;

public partial class GameAuto : Node {
    public GameAuto Inst;

    public Controller Player;

    public override void _Ready() {
        if(Inst == null) Inst = this;
        else this.QueueFree();
    }
}
