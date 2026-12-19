using Godot;
using System;

public partial class RaceFinished : CanvasLayer
{
	[Export] ColorRect _bg;
	[Export] Label _betLBL;
	[Export] Label _placementLBL;
	[Export] Label _winningsLBL;
	// Called when the node enters the scene tree for the first time.
	
	public void _on_return_button_pressed()
	{
		GD.Print("Switching to Hub");
		SceneManager.Instance.SwitchScene("uid://cj6lr3m1degak");
	}
	public void _on_main_update_bet(int betTXT)
	{
		_betLBL.Text = $"You Bet: $"+betTXT.ToString();
	}
	public void _on_main_update_rank(string rankTXT)
	{
		_placementLBL.Text = rankTXT;
	}
	public void _on_main_update_winnings(int winningsTXT)
	{
		_winningsLBL.Text = $"You Won: $"+winningsTXT.ToString();
	}
}
