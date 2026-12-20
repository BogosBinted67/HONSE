using Godot;
using System;

public partial class Title : CanvasLayer
{
	[Export] TextureRect _BG;
	[Export] Texture2D darkTitle;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (GameManager.Instance.isDarkHonsePurchased == true)
		{
			_BG.Texture = darkTitle;
		}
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
	public void _on_animation_player_animation_finished()
	{
		this.Visible = true;
	}
	public void _on_quit_btn_pressed()
	{
		GetTree().Quit();
	}
}
