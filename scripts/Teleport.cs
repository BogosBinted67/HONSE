using Godot;
using System;

public partial class Teleport : Area2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void _on_body_entered(Node2D col)
	{
		if (col is Player player)
		{
			player.CallDeferred("Teleport");
		}
	}

}
