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

	/* public void SwitchScene(string sceneID)
	{
<<<<<<< Updated upstream
		CallDeferred
=======
		CallDeferred(MethodName.DefferedSwitchScene, sceneID);
>>>>>>> Stashed changes
	}
	private void DefferedSwitchSecene(string sceneID)
	{
		Error err = GetTree()
	} */
}
