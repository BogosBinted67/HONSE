using Godot;
using System;

public partial class TrainOver : CanvasLayer
{
	[Export] ProgressBar _speedBar;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	
	public void _on_return_button_pressed()
	{
		GD.Print("Switching to Hub");
		SceneManager.Instance.SwitchScene("uid://cj6lr3m1degak");
	}
	public void _on_mini_game_update_speed(int newSpeed)
	{
		_speedBar.Value = newSpeed;
	}
}
