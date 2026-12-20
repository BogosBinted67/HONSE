using Godot;
using System;

public partial class Player : RigidBody2D
{
	[Signal] public delegate int UpdateHealthEventHandler(int newHealth);
	[Export] AnimatedSprite2D _animSprite;
	[Export] RayCast2D _ray;
	[Export] AudioStreamPlayer2D _neigh;
	[Export] AudioStreamPlayer2D _gallop;
	[Export] AudioStreamPlayer2D _hurt;
	[Export] AudioStreamPlayer2D _jump;
	[Export] AudioStreamPlayer2D _loose;
	[Export] AudioStreamPlayer2D _train;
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
			_hurt.Play();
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
		
		if (_gallop.Playing == false && currentState != State.RUNNING || currentState != State.WALKING)
		{
			_gallop.Play();
		}
	}
	public void _on_timer_timeout()
	{
		int r = GD.RandRange(1,10);
		if (r >= 2 && r <=5 )
		{
			_neigh.Play();
		}
	}
	public override void _PhysicsProcess(double delta)
	{
		if (currentState == State.RUNNING && Input.IsActionJustPressed("jump") &&
		GetTree().CurrentScene.Name == "MiniGame")
		{
			if (isGrounded == true)
			{
				_jump.Play();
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
					_animSprite.Play("dark_walk");
				}
				else
				{
					_animSprite.Play("new_walk");
				}

				break;
			case State.WALKING:
				if (GameManager.Instance.isDarkHonsePurchased == true)
				{
					_animSprite.Play("dark_walk");
				}
				else
				{
					_animSprite.Play("new_walk");
				}
				_gallop.Play();
				break;
			case State.RUNNING:
				if (GameManager.Instance.isDarkHonsePurchased == true)
				{
					_animSprite.Play("dark_run");
				}
				else
				{
					_animSprite.Play("new_run");
				}
				_gallop.Play();
				break;
			case State.VICTORY:
				if (GameManager.Instance.isDarkHonsePurchased == true)
				{
					_animSprite.Play("dark_nod");
				}
				else
				{
					_animSprite.Play("new_nod");
				}
				LinearDamp = 1;
				break;
			case State.ACCEPT:
				if (GameManager.Instance.isDarkHonsePurchased == true)
				{
					_animSprite.Play("dark_nod");
				}
				else
				{
					_animSprite.Play("new_nod");
				}
				break;
			case State.DECLINE:
				if (GameManager.Instance.isDarkHonsePurchased == true)
				{
					_animSprite.Play("dark_shake");
				}
				else
				{
					_animSprite.Play("new_shake");
				}
				_loose.Play();
				break;
		}
	}
}
