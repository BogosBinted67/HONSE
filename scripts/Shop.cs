using Godot;
using System;

public partial class Shop : CanvasLayer
{
	[Export] ColorRect _bg;
	[Export] public Label _price;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_price.Text = GameManager.Instance.Purchased;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
