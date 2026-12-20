using Godot;
using System;

public partial class Rival : RigidBody2D
{

	int temp;
	[Export] AnimatedSprite2D _animSprite;
	[Export] AudioStreamPlayer2D _neigh;
	[Export] AudioStreamPlayer2D _gallop;
	[Export] Timer _timer;
	public enum State
	{
		IDLE,
		WALKING,
		RUNNING,
		VICTORY,
		ACCEPT,
		DECLINE,
	}
	public State currentState = State.IDLE;
	[Export] int baseSpeed = 100;
	[Export] int speed = GD.RandRange(10, 20);
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ChangeState(State.IDLE);
		_animSprite.Modulate = Color.FromHsv(GD.Randf(),GD.Randf(),GD.Randf(), 1.0f);
	}
	public void _on_timer_timeout()
	{
		int r = GD.RandRange(1,10);
		if (r >= 2 && r <=5 )
		{
			_neigh.Play();
		}
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta	)
	{

		if (_gallop.Playing == false && currentState != State.RUNNING || currentState != State.WALKING)
		{
			_gallop.Play();
		}

	}
	public override void _IntegrateForces(PhysicsDirectBodyState2D phyState)
	{
		if (currentState == State.RUNNING)
		{
			
			Vector2 velocity = phyState.LinearVelocity;

			velocity.X = baseSpeed  * speed;
			phyState.LinearVelocity = velocity;

		}
	}
	public void ChangeState(State newState)
	{
		currentState = newState;
		switch (currentState)
		{
			case State.IDLE:
			_animSprite.Play("new_walk");
				break;
			case State.WALKING:
				_animSprite.Play("new_walk");
				break;
			case State.RUNNING:
				_animSprite.Play("new_run");
				break;
			case State.VICTORY:
				LinearDamp = 1;
				break;
			case State.ACCEPT:
				_animSprite.Play("new_nod");
				break;
			case State.DECLINE:
				_animSprite.Play("new_shake");
				break;
		}
	}
}
