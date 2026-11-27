using Godot;

public partial class DebugAuto : Node {
    public override void _UnhandledKeyInput(InputEvent @ev) {
        if (@ev.IsActionPressed(Consts.InputMap.Esc))
            this.GetTree().Quit();
    }

    public override void _Ready() {
        GD.PrintRich("[color=yellow][DebugAutoload] Running[/color]");
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }
}
