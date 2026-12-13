using Godot;

public partial class AudioManager : Node {
    SignalBus signalBus;
    AudioStreamPlayer player;

    public override void _UnhandledKeyInput(InputEvent @ev) {
        if(@ev.IsActionPressed(Consts.InputMap.PauseMusic) && player.Playing)
            HandleAudioStop();
    }

    public override void _Ready() {
        signalBus = this.GetNode<SignalBus>(Consts.Paths.SIGNAL_BUS);
        player = this.GetNode<AudioStreamPlayer>("AudioStreamPlayer");

        signalBus.PlayAudio += HandleAudioPlay;
    }


    // ----------------
    // ----------------

    void HandleAudioPlay(AudioStream audio, string _) {
        player.Stream = audio;
        player.Play();
    }

    void HandleAudioStop() {
        player.Stop();
        signalBus.EmitSignal(SignalBus.SignalName.StopAudio);
    }
}
