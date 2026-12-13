using Godot;
using System;

public partial class FlightText : MarginContainer {
	GameAuto gameAuto;

	public override void _Ready() {
		gameAuto = this.GetNode<GameAuto>(Consts.Paths.GAME_AUTO);
		this.Visible = false;
	}

	public override void _Process(double delta) {
		this.Visible = gameAuto.Player.CanFly;
	}
}
