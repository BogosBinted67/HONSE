using Godot;
using System;

public partial class BettingScreen : CanvasLayer
{
	[Signal]public delegate int UpdateBetAmountEventHandler(int newBet);
	[Export] Label	_enterBetLBL;
	[Export] Label _betAmountLBL;
	int bet = 0;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_enterBetLBL.Text = $"Enter Bet Amount";
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void _on_bet_1_btn_pressed()
	{
		if (GameManager.Instance.Money >= 1)
		{
			_enterBetLBL.Text = $"Enter Bet Amount";
			bet++;
			GameManager.Instance.RemoveMoney(1);
			EmitSignal(SignalName.UpdateBetAmount, bet);
		}
		else
		{
			_enterBetLBL.Text = $"Insufficeinet funds";
		}
		
	}
	public void _on_bet_100_btn_pressed()
	{
		if (GameManager.Instance.Money >= 100)
		{
			_enterBetLBL.Text = $"Enter Bet Amount";
			bet += 100;
			GameManager.Instance.RemoveMoney(100);
			EmitSignal(SignalName.UpdateBetAmount, bet);
		}
		else
		{
			_enterBetLBL.Text = $"Insufficeinet funds";
		}
	}
	public void _on_update_bet_amount(int newBet)
	{
		_betAmountLBL.Text = "$"+ newBet;
	}
}
