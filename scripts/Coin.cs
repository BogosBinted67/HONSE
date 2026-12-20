using Godot;
using System;

public partial class Coin : Area2D
{
	
	public void _on_body_entered(Node2D col)
	{
		if (col is Player player)
		{
			GameManager.Instance.AddMoney(10);
			GD.Print("Money: ", GameManager.Instance.Money);
			QueueFree();
		}
	}
	public void _on_despawn_screen_exited()
	{
		QueueFree();
	}
}
