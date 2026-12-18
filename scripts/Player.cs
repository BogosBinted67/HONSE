using Godot;
using System;

public partial class Player : RigidBody2D
{
	[Signal] public delegate int UpdateHealthEventHandler(int newHealth);
	[Export] AnimatedSprite2D _animSprite;
	[Export] RayCast2D _ray;
	[Export] Marker2D _teleport;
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
	[Export] public int Speed = 5;
	[Export] float jump = 400;

	bool isGrounded = true;
	bool canTelport = false;
	[Export] int lives = 3;
	public int Lives 
	{
		get
		{
			return lives;
		}
		set
		{
			lives--;
			EmitSignal(SignalName.UpdateHealth, lives);
		}
	}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ChangeState(State.IDLE);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}
	public override void _PhysicsProcess(double delta)
	{
		if (currentState == State.RUNNING && Input.IsActionJustPressed("jump") && GetTree().CurrentScene.Name == "MiniGame")
		{
			if (isGrounded == true)
			{
				GD.Print("jump");
				LinearVelocity += Vector2.Up * baseSpeed * jump * (float)delta;
				isGrounded = false;
			}

		}

		if (_ray.IsColliding())
		{
			GodotObject collider = _ray.GetCollider();
			if (collider is TileMapLayer tile && tile.IsInGroup("ground"))
			{
				/* GD.Print("grounded is true"); */
				isGrounded = true;

			}
		}
	}
	public override void _IntegrateForces(PhysicsDirectBodyState2D phyState)
	{

		if (currentState == State.RUNNING)
		{
			Vector2 velocity = phyState.LinearVelocity;
			/* Transform2D pos = phyState.Transform;
			if (canTelport == true)
			{
				pos.Origin = _teleport.Position;
				phyState.Transform = pos;
				canTelport = false;
			} */
			velocity.X =  baseSpeed * Speed;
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
	public void Teleport()
	{
		canTelport = true;
	}
}
