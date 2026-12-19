using Godot;
using System;

public partial class GameManager : Node
{
	public static GameManager Instance {get; private set;}

	public int Speed = 5;
	public int Money = 10000;
	public int MoneyBetted = 0;
	public String Purchased = $"10,000";
	public bool isDarkHonsePurchased = false;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
	}
	public void AddSpeed(int increment)
	{
		Speed += increment;
	}
	public void AddMoney(int increment)
	{
		Money += increment;
	}
	public void RemoveMoney(int increment)
	{
		Money -= increment;
	}
	public void BetMoney(int increment)
	{
		MoneyBetted += increment;
	}
	public void DarkHonsePurchased(bool Purchased)
	{
		isDarkHonsePurchased = Purchased;
	}

}
