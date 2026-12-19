using Godot;
using System;

public partial class Fence : Node2D
{
	public void _on_hitbox_body_entered(Node2D col)
	{
		if (col is Player player)
		{
			player.Lives--;
			GD.Print("Lives: ", player.Lives);
		}
	}
	public void _on_scorebox_body_entered(Node2D col)
	{
		if (col is Player player)
		{
			player.Speed++;
			GameManager.Instance.AddSpeed(1);
			GD.Print("Speed: ", player.Speed);
			
		}
	}
	public void _on_despawn_screen_exited()
	{
		QueueFree();
	}
}
