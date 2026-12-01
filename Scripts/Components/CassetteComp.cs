using Godot;

public partial class CassetteComp : Node {
    SignalBus signalBus;

    [Export] AudioStream audio;
    [Export(PropertyHint.MultilineText)] public string lyrics = "Placeholder lyrics";
    [Export] bool showLyrics = true;


    public override void _Ready() => signalBus = this.GetNode<SignalBus>(Consts.Paths.SIGNAL_BUS);
    void DoInteract() => signalBus.EmitSignal(SignalBus.SignalName.PlayAudio, audio, showLyrics ? lyrics : "");
}
