using Godot;
using System;

public partial class Hub : Node
{
	[Export] Marker2D _spawn;
	[Export] Player _player;
	[Export] Label _balance;
	[Export] Label _betAmount;
	[Export] ProgressBar _speedBar;
	string bal = $"Balance: $";
	string bet = $"$";
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_player.Position = _spawn.Position;
		_speedBar.Value = GameManager.Instance.Speed;
		_balance.Text = bal + GameManager.Instance.Money;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void _on_train_btn_pressed()
	{
		GD.Print("Switching to training");
		SceneManager.Instance.SwitchScene("uid://y200qkvgtu2e");
	}
	public void _on_back_btn_pressed()
	{
		GD.Print("Switching to Title");
		SceneManager.Instance.SwitchScene("uid://bljolg553n054");
	}
	public void _on_race_btn_pressed()
	{
		
		GD.Print("Switching to Race");
		SceneManager.Instance.SwitchScene("uid://hbmhqwtuwbmp");
	}
	public void _on_shop_button_pressed()
	{
		GD.Print("Open Shop");
		// make the shop canvas layer visible
		// have button to purchase Dark Honse
	}
}
