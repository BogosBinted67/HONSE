using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

public partial class Main : Node
{
	[Signal] public delegate string UpdateRankEventHandler(string newRank);
	[Signal] public delegate int UpdateBetEventHandler(string bet);
	[Signal] public delegate int UpdateWinningsEventHandler(string winnings);

	[Export] Array<Label> _placement;
	[Export] Array<Marker2D> _spawn;
	[Export] Array<Rival> _rival;
	[Export] Array<Node2D> _racers;
	[Export] Player _player;
	[Export] Label _countdownLBL;
	[Export] Timer _countdownTimer;
	[Export] FinishLine _finishLine;
	[Export] Marker2D _finishLineMarker;
	[Export] AudioStreamPlayer2D _raceBeginSFX;
	[Export] AudioStreamPlayer2D _bgMusic;
	[Export] CanvasLayer _finishScreen;

	string placeFirst = $"1st";
	string placeSecond = $"2nd";
	string placeThird = $"3rd";
	string placeFourth = $"4th";
	int bet;
	int betWon;
	string finishPlace = string.Empty;

	[Export] public Array<bool> finished = new Array<bool>();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		for (int i = 0; i < _racers.Count; i++)
		{
			_racers[i].Position = _spawn[i].Position;
		}
		_player.Speed = GameManager.Instance.Speed;
		GD.Print("Player Speed:", _player.Speed);
		GD.Print("GameManager Speed:", GameManager.Instance.Speed);
		
		bet = GameManager.Instance.MoneyBetted;
		EmitSignal(SignalName.UpdateBet, bet);
		GD.Print("Game Manager Bet Money: ", bet);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		float time = (float)_countdownTimer.TimeLeft;
		_countdownLBL.Text = time.ToString("F0");

		
		if (finished[0] == false)
		{
			DeterminePlacement();
		}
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
			finished[0] = true;
			_player.ChangeState(Player.State.VICTORY);	
			_finishScreen.Visible = true;
			GetWinner();
		}
		if (col is Rival rival)
		{
			GD.Print("Rival Finished");
			rival.ChangeState(Rival.State.VICTORY);
			if (col.IsInGroup("rival1"))
			{
				finished[1] = true;
			}
			if (col.IsInGroup("rival2"))
			{
				finished[2] = true;
			}
			if (col.IsInGroup("rival3"))
			{
				finished[3] = true;
			}

		}
		
	}

	public void DeterminePlacement()
	{
		List<float> distance = new List<float>();
		float pDistance = _racers[0].GlobalPosition.DistanceTo(_finishLineMarker.GlobalPosition);
		float rOneDistance = _racers[1].GlobalPosition.DistanceTo(_finishLineMarker.GlobalPosition);
		float rTwoDistance = _racers[2].GlobalPosition.DistanceTo(_finishLineMarker.GlobalPosition);
		float rThreeDistance = _racers[3].GlobalPosition.DistanceTo(_finishLineMarker.GlobalPosition);
		distance.Add(pDistance);
		distance.Add(rOneDistance);
		distance.Add(rTwoDistance);
		distance.Add(rThreeDistance);

		distance.Sort();
		for (int i = 0; i < _racers.Count; i++)
		{
			if (pDistance == distance[i])
			{
				if (i == 0)
				{
					_placement[0].Text = placeFirst;
				}
				else if (i == 1)
				{
					_placement[0].Text = placeSecond;
				}
				else if (i == 2)
				{
					_placement[0].Text = placeThird;
				}
				else if (i == 3)
				{
					_placement[0].Text = placeFourth;
				}
			}
			if (rOneDistance == distance[i])
			{
				if (i == 0)
				{
					_placement[1].Text = placeFirst;
				}
				else if (i == 1)
				{
					_placement[1].Text = placeSecond;
				}
				else if (i == 2)
				{
					_placement[1].Text = placeThird;
				}
				else if (i == 3)
				{
					_placement[1].Text = placeFourth;
				}
			}
			if (rTwoDistance == distance[i])
			{
				if (i == 0)
				{
					_placement[2].Text = placeFirst;
				}
				else if (i == 1)
				{
					_placement[2].Text = placeSecond;
				}
				else if (i == 2)
				{
					_placement[2].Text = placeThird;
				}
				else if (i == 3)
				{
					_placement[2].Text = placeFourth;
				}
			}
			if (rThreeDistance == distance[i])
			{
				if (i == 0)
				{
					_placement[3].Text = placeFirst;
				}
				else if (i == 1)
				{
					_placement[3].Text = placeSecond;
				}
				else if (i == 2)
				{
					_placement[3].Text = placeThird;
				}
				else if (i == 3)
				{
					_placement[3].Text = placeFourth;
				}
			}
		}

	}
	public void GetWinner()
	{
		if (_placement[0].Text == placeFirst)
		{
			finishPlace = $"You Placed, First!";
			betWon = GameManager.Instance.MoneyBetted * 10;
			betWon += 1000;
			GameManager.Instance.AddMoney(betWon);
			GD.Print("Gamem Manager Money: ", GameManager.Instance.Money);
			_player.ChangeState(Player.State.VICTORY);
		}
		else if (_placement[0].Text == placeSecond)
		{
			finishPlace = $"You Placed, Second!";
			betWon = GameManager.Instance.MoneyBetted * 5;
			betWon += 500;
			GameManager.Instance.AddMoney(betWon);
			GD.Print("Gamem Manager Money: ", GameManager.Instance.Money);
		}
		else if (_placement[0].Text == placeThird)
		{
			finishPlace = $"You Placed, Third!";
			betWon = GameManager.Instance.MoneyBetted * 2;
			betWon += 250;
			GameManager.Instance.AddMoney(betWon);
			GD.Print("Gamem Manager Money: ", GameManager.Instance.Money);
		}
		else if (_placement[0].Text == placeFourth)
		{
			finishPlace = $"You Placed, Last.";
			betWon = GameManager.Instance.MoneyBetted * 0;
			GameManager.Instance.AddMoney(betWon);
			GD.Print("Gamem Manager Money: ", GameManager.Instance.Money);
			_player.ChangeState(Player.State.DECLINE);
		}
		EmitSignal(SignalName.UpdateBet, GameManager.Instance.MoneyBetted);
		EmitSignal(SignalName.UpdateWinnings, betWon);
		EmitSignal(SignalName.UpdateRank, finishPlace);
	}
}
