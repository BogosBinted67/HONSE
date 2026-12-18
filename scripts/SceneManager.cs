using Godot;
using System;

public partial class SceneManager : Node
{
	// Called when the node enters the scene tree for the first time.
	public SceneManager Intstace  {get; private set;}
	public override void _Ready()
	{
		Intstace = this;
	}

	/* public void SwitchScene(string sceneID)
	{
		CallDeferred
	}
	private void DefferedSwitchSecene(string sceneID)
	{
		Error err = GetTree()
	} */
}
