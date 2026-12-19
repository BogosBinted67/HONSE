using Godot;
using System;

public partial class Player : RigidBody2D
{
	[Signal] public delegate int UpdateHealthEventHandler(int newHealth);
	[Export] AnimatedSprite2D _animSprite;
	[Export] RayCast2D _ray;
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
		if (GameManager.Instance.isDarkHonsePurchased == true)
		{

		}
		else
		{
			ChangeState(State.IDLE);
		}

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}
	public override void _PhysicsProcess(double delta)
	{
		if (currentState == State.RUNNING && Input.IsActionJustPressed("jump") &&
		GetTree().CurrentScene.Name == "MiniGame")
		{
			if (isGrounded == true)
			{
				GD.Print("jump");
				LinearVelocity += Vector2.Up * baseSpeed * jump * (float)delta;
				isGrounded = false;
			}

		}

		if (_ray.IsColliding() && LinearVelocity.Y >= 0)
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
		Vector2 velocity = phyState.LinearVelocity;
		if (GetTree().CurrentScene.Name == "Hub")
		{
			ChangeState(State.WALKING);
			Vector2I screenSize = GetWindow().Size;
			Vector2 target = GetGlobalMousePosition();
			/* GD.Print(target); */
			Vector2 mouseDis = target - this.GlobalPosition;
			Vector2 flip = screenSize / 2;
			if (mouseDis.Length() > 6f)
			{
				velocity.X = mouseDis.Normalized().X * baseSpeed * Speed;
			}
			if (target < flip)
			{
				_animSprite.FlipH = true;
			}
			else
			{
				_animSprite.FlipH = false;
			}
			Transform2D pos = phyState.Transform;
			pos.Origin.X = Mathf.Wrap(pos.Origin.X, 0, screenSize.X);
			phyState.Transform = pos;
		}

		if (currentState == State.RUNNING)
		{
			velocity.X = baseSpeed * Speed;

		}
		phyState.LinearVelocity = velocity;

	}
	public void ChangeState(State newState)
	{
		currentState = newState;
		switch (currentState)
		{
			case State.IDLE:
				if (GameManager.Instance.isDarkHonsePurchased == true)
				{

				}
				break;
			case State.WALKING:
				if (GameManager.Instance.isDarkHonsePurchased == true)
				{

				}
				else
				{
					_animSprite.Play("walking");
				}

				break;
			case State.RUNNING:
				if (GameManager.Instance.isDarkHonsePurchased == true)
				{

				}
				else
				{
					_animSprite.Play("running");
				}

				break;
			case State.VICTORY:
				if (GameManager.Instance.isDarkHonsePurchased == true)
				{

				}
				else
				{

				}
				LinearDamp = 1;
				break;
			case State.ACCEPT:
				if (GameManager.Instance.isDarkHonsePurchased == true)
				{
					_animSprite.Play("nod");
				}

				break;
			case State.DECLINE:
				if (GameManager.Instance.isDarkHonsePurchased == true)
				{

				}
				else
				{
					_animSprite.Play("head_shake");
				}
				break;
		}
	}
}
