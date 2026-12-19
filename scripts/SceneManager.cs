using Godot;
using System;

public partial class SceneManager : Node
{
	// Called when the node enters the scene tree for the first time.
	public static SceneManager Instance  {get; private set;}
	public override void _Ready()
	{
		Instance = this;
	}

	public void SwitchScene(string sceneID)
	{
		CallDeferred(MethodName.DefferedSwitchScene, sceneID);
	}
	private void DefferedSwitchScene(string sceneID)
	{
		Error err = GetTree().ChangeSceneToFile(sceneID);
		if (err != Error.Ok)
		{
			GD.PrintErr($"Failed to load '{sceneID}': {err}");
		}
	}
}
