using Godot;
using System;

public partial class Rival : RigidBody2D
{

	int temp;
	[Export] AnimatedSprite2D _animSprite;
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
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta	)
	{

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
				break;
			case State.WALKING:
				_animSprite.Play("walking");
				break;
			case State.RUNNING:
				_animSprite.Play("running");
				break;
			case State.VICTORY:
				LinearDamp = 1;
				break;
			case State.ACCEPT:
				_animSprite.Play("nod");
				break;
			case State.DECLINE:
				_animSprite.Play("head_shake");
				break;
		}
	}
}
