using Godot;
using Godot.Collections;
using System;

public partial class MiniGame : Node
{
	[Signal] public delegate int UpdateSpeedEventHandler(int newSpeed);

	[Export] PackedScene _fence;
	[Export] PackedScene _obstacle;
	[Export] PackedScene _coin;
	[Export] Player _player;
	[Export] Label _countdownLBL;
	[Export] Timer _countdownTimer;
	[Export] Marker2D _spawn;
	[Export] TileMapLayer _tiles;
	[Export] Array<TextureRect> _lifeSprites;
	[Export] TrainOver _trainOver;
	int chunkRange = 16;
	int fenceSpawnRange = 20;
	int lastCheckTileX = int.MinValue;
	bool canSpawn = true;
	[Export] AudioStreamPlayer2D _bgMusic;
	[Export] Texture2D darkIcon;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_player.Position = _spawn.Position;
		_player.Speed = GameManager.Instance.Speed;
		GD.Print("Player Speed:", _player.Speed);
		GD.Print("GameManager Speed:", GameManager.Instance.Speed);
		if (GameManager.Instance.isDarkHonsePurchased == true)
		{
			for (int i = 0; i < _lifeSprites.Count; i++)
			{
				_lifeSprites[i].Texture = darkIcon;
			}	
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_bgMusic.Playing == false)
		{
			_bgMusic.Play();
		}
		float time = (float)_countdownTimer.TimeLeft;
		_countdownLBL.Text = time.ToString("F0");

		Array<Vector2I> generatedTiles = _tiles.GetUsedCells();
		Vector2 playerPos = _tiles.ToLocal(_player.GlobalPosition);
		Vector2I tileCoords = _tiles.LocalToMap(playerPos);
		Vector2 localPos = _tiles.MapToLocal(tileCoords);
		Vector2 globalPos = _tiles.ToGlobal(localPos);
		/* GD.Print(tileCoords); */
		/* GD.Print(globalPos); */
		if (tileCoords.X != lastCheckTileX && tileCoords.X % chunkRange == 0)
		{
			lastCheckTileX = tileCoords.X;
			for (int i = 0; i < chunkRange; i++)
			{
				SpawnTiles(new Vector2I(tileCoords.X + chunkRange + i, 1), 0, new Vector2I(0, 0));
				SpawnTiles(new Vector2I(tileCoords.X + chunkRange + i, 2), 1, new Vector2I(0, 0));
				SpawnTiles(new Vector2I(tileCoords.X + chunkRange + i, 3), 1, new Vector2I(0, 0));
				SpawnTiles(new Vector2I(tileCoords.X + chunkRange + i, 4), 1, new Vector2I(0, 0));
				SpawnTiles(new Vector2I(tileCoords.X + chunkRange + i, 5), 1, new Vector2I(0, 0));
				
			}
			if (tileCoords.X % fenceSpawnRange == 0)
			{
				int chance = GD.RandRange(0, 1);
				if (chance == 1)
				{
					SpawnFence((int)globalPos.X + 2000);
					GD.Print("Fence spawned");
				}
				else
				{
					int chancef = GD.RandRange(0, 1);
					if (chancef == 1)
					{
						SpawnObstacle((int)globalPos.X + 2000);
						GD.Print("obstacle spawned");
					}
					else
					{
						SpawnCoin((int)globalPos.X + 2000);
						GD.Print("coin spawned");
					}
				}
			}
		}

		for (int i = 0; i < generatedTiles.Count; i++)
		{
			if (generatedTiles[i].X < tileCoords.X - chunkRange)
			{
				RemoveTiles(generatedTiles[i]);
				/* GD.Print("chunk deleted"); */
			}
		}
	}

	public void _on_countdown_timeout()
	{
		_player.ChangeState(Player.State.RUNNING);
		_countdownLBL.Hide();
	}
	public void SpawnTiles(Vector2I tileCoord, int sourceID, Vector2I atlasCoord)
	{
		_tiles.SetCell(tileCoord, sourceID, atlasCoord);
	}
	public void RemoveTiles(Vector2I tileCoord)
	{
		_tiles.EraseCell(tileCoord);
	}
	public void SpawnFence(int xPos)
	{
		Fence f = (Fence)_fence.Instantiate();
		AddChild(f);
		f.GlobalPosition = new Vector2(xPos, f.GlobalPosition.Y);
	}
	public void SpawnObstacle(int xPos)
	{
		Obstacle o = (Obstacle)_obstacle.Instantiate();
		AddChild(o);
		o.GlobalPosition = new Vector2(xPos, o.GlobalPosition.Y);
	}
	public void SpawnCoin(int xPos)
	{
		Coin c = (Coin)_coin.Instantiate();
		AddChild(c);
		c.GlobalPosition = new Vector2(xPos, c.GlobalPosition.Y);
	}

	void _on_player_update_health(int life)
	{
		if (life <= 2)
		{
			_lifeSprites[2].Visible = false;
		}
		if (life <= 1)
		{
			_lifeSprites[1].Visible = false;
		}
		if (life <= 0)
		{
			_lifeSprites[0].Visible = false;
			_player.ChangeState(Player.State.DECLINE);
			_trainOver.Visible = true;
			EmitSignal(SignalName.UpdateSpeed, GameManager.Instance.Speed);
		}
	}

}
