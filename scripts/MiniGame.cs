using Godot;
using Godot.Collections;
using System;

public partial class MiniGame : Node
{
	[Export] PackedScene _fence;
	[Export] Player _player;
	[Export] Label _countdownLBL;
	[Export] Timer _countdownTimer;
	[Export] Marker2D _spawn;
	[Export] TileMapLayer _tiles;
	[Export] RayCast2D _chunkRay;
	int chunkRange = 16;
	Vector2 playerPos;
	Vector2I tileCoords;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_player.Position = _spawn.Position;
		/* SpawnTiles(new Vector2I(34,1), 0,new Vector2I(0,0)); */
		/* RemoveTiles(new Vector2I(3,1)); */
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Array<Vector2I> generatedTiles = _tiles.GetUsedCells();
		float time = (float)_countdownTimer.TimeLeft;
		_countdownLBL.Text = time.ToString("F0");
		playerPos = _tiles.ToLocal(_player.GlobalPosition);
		tileCoords = _tiles.LocalToMap(playerPos);
		GD.Print(tileCoords);
		if (tileCoords.X % chunkRange == 0)
		{
			for (int i = 0; i < chunkRange; i++)
			{
				SpawnTiles(new Vector2I(tileCoords.X + chunkRange + i, 1),0,new Vector2I(0,0));
			}
		}
		for (int i = 0; i < generatedTiles.Count; i++)
		{
			if (generatedTiles[i].X < tileCoords.X - chunkRange)
			{
				RemoveTiles(generatedTiles[i]);
				GD.Print("chunk deleted");
			}
		}
	}
    public override void _PhysicsProcess(double delta)
    {
       /*  if (_chunkRay.IsColliding())
		{
			GodotObject collider = _chunkRay.GetCollider();
			if (collider is TileMapLayer tile && tile.IsInGroup("ground"))
			{
				Vector2 offset = _chunkRay.TargetPosition.Normalized() * 0.1f;
				Vector2 hit = tile.ToLocal(_chunkRay.GetCollisionPoint() + offset);
				tileCoords = tile.LocalToMap(hit);
			}
		} */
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
	
}
