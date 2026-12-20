using Godot;
using System;

public partial class Credits : CanvasLayer
{
	[Export] AnimationPlayer	_animPlay;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void _on_credits_btn_pressed()
	{
		this.Visible = true;
		_animPlay.Play("credits");
	}
	
}
