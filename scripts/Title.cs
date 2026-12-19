using Godot;
using System;

public partial class Title : CanvasLayer
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void _on_start_btn_pressed()
	{
		GD.Print("Switching to Hub");
		SceneManager.Instance.SwitchScene("uid://cj6lr3m1degak");
	}
	public void _on_settings_btn_pressed()
	{
		
	}
	public void _on_quit_btn_pressed()
	{
		GetTree().Quit();
	}
}
