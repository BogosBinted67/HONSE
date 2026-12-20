using Godot;
using System;

public partial class Obstacle : Area2D
{

	public void _on_body_entered(Node2D col)
	{
		if (col is Player player)
		{
			player.Lives--;
			GD.Print("Lives: ", player.Lives);
		}
	}
	public void _on_despawn_screen_exited()
	{
		QueueFree();
	}
}
