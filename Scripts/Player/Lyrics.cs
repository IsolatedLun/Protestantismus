using Godot;

public partial class Lyrics : MarginContainer {
    SignalBus signalBus;
    Label nLyrics;

    public override void _Ready() {
        signalBus = this.GetNode<SignalBus>(Consts.Paths.SIGNAL_BUS);
        nLyrics = this.GetNode<Label>("%LyricsLabel");

        nLyrics.Visible = false;
        signalBus.PlayAudio += HandlePlay;
        signalBus.StopAudio += HandleStop;
    }

    // ----------------
    // ----------------

    void HandlePlay(AudioStream _, string lyrics) {
        nLyrics.Visible = true;
        nLyrics.Text = lyrics;
    }

    void HandleStop() {
        nLyrics.Visible = false;
        nLyrics.Text = "";
    }
}
