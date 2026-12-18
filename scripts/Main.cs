using Godot;
using Godot.Collections;
using System;

public partial class Main : Node
{


	[Export] Array<Label> _placement;
	[Export] Array<Marker2D> _spawn;
	[Export] Array<Rival> _rival;
	[Export] Player _player;
	[Export] Label _countdownLBL;
	[Export] Timer _countdownTimer;
	[Export] FinishLine _finishLine;
	[Export] AudioStreamPlayer2D _raceBeginSFX;
	[Export] AudioStreamPlayer2D _bgMusic;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_player.Position = _spawn[0].Position;
		_rival[0].Position = _spawn[1].Position;
		_rival[1].Position = _spawn[2].Position;
		_rival[2].Position = _spawn[3].Position;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		float playerDistance = _player.GlobalPosition.DistanceTo(_rival[0].GlobalPosition);
		float time = (float)_countdownTimer.TimeLeft;
		_countdownLBL.Text = time.ToString("F0");
	
		/* if (rivalDistance < playerDistance)
		{
			_placement[1].Text = "1st";
			_placement[0].Text = "2nd";
		}
		else if(  playerDistance < rivalDistance)
		{
			_placement[1].Text = "2nd";
			_placement[0].Text = "1st";
		} */
	}

	public void CheckPosition(float pos, float comparedPos)
	{

	}
	public void _on_countdown_timeout()
	{
		_bgMusic.Play();
		_player.ChangeState(Player.State.RUNNING);
		for (int i = 0; i < _rival.Count; i++)
		{
			_rival[i].ChangeState(Rival.State.RUNNING);
		}
		_countdownLBL.Hide();
	}

	public void _on_finish_line_body_entered(Node2D col)
	{
		if (col.IsInGroup("player"))
		{
			GD.Print("Player Finished");
			_player.ChangeState(Player.State.VICTORY);
		}
		if (col is Rival rival)
		{
			GD.Print("Rival Finished");
			rival.ChangeState(Rival.State.VICTORY);

		}
	}
}
