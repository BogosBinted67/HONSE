using Godot;
using System;

public partial class Hub : Node
{

	[Signal] public delegate int UpdateBalanceEventHandler(int newBal);

	[Export] Marker2D _spawn;
	[Export] Player _player;
	[Export] Label _balance;
	[Export] Label _betAmount;
	[Export] Label _darkHonsePrice;
	[Export] ProgressBar _speedBar;
	string bal = $"Balance: $";
	string bet = $"$";

	int darkHonsePrice = 10000;
	[Export] CanvasLayer _shopScreen;
	[Export] CanvasLayer _ui;
	[Export] CanvasLayer _bettngScreen;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_player.Position = _spawn.Position;
		_speedBar.Value = GameManager.Instance.Speed;
		_balance.Text = bal + GameManager.Instance.Money;
	}

	public void _on_train_btn_pressed()
	{
		GD.Print("Switching to training");
		SceneManager.Instance.SwitchScene("uid://y200qkvgtu2e");
	}
	public void _on_back_btn_pressed()
	{
		GD.Print("Switching to Title");
		SceneManager.Instance.SwitchScene("uid://bljolg553n054");
	}
	public void _on_race_btn_pressed()
	{

		GD.Print("Switching to Race");
		SceneManager.Instance.SwitchScene("uid://hbmhqwtuwbmp");
	}
	public void _on_shop_button_pressed()
	{
		GD.Print("Open Shop");
		_ui.Visible = false;
		_shopScreen.Visible = true;
		// make the shop canvas layer visible
		// have button to purchase Dark Honse
	}
	public void _on_shop_back_btn_pressed()
	{
		_shopScreen.Visible = false;
		_ui.Visible = true;
	}
	public void _on_bet_btn_pressed()
	{
		_ui.Visible = false;
		_bettngScreen.Visible = true;
	}
	public void _on_bet_back_btn_pressed()
	{
		_bettngScreen.Visible = false;
		_ui.Visible = true;
	}
	public void _on_dark_honse_btn_pressed()
	{
		if (GameManager.Instance.isDarkHonsePurchased == false)
		{
			_darkHonsePrice.Text = bet + darkHonsePrice.ToString();
			if (GameManager.Instance.Money >= darkHonsePrice)
			{
				GameManager.Instance.RemoveMoney(darkHonsePrice);
				_balance.Text = bal + GameManager.Instance.Money.ToString();
				_darkHonsePrice.Text = "Purchased";
				EmitSignal(SignalName.UpdateBalance, GameManager.Instance.Money);
				GameManager.Instance.DarkHonsePurchased(true);
			}
			else
			{
				_darkHonsePrice.Text = "Insufficiet Funds";
			}
		}
		else
		{
			_darkHonsePrice.Text = "Purchased";
		}
	}
	public void _on_betting_screen_update_bet_amount(int newBet)
	{
		_betAmount.Text = "$" + newBet.ToString();
		GameManager.Instance.BetMoney(newBet);
		EmitSignal(SignalName.UpdateBalance, GameManager.Instance.Money);
	}
	public void _on_update_balance(int newBal)
	{
		_balance.Text = $"Balance: $" + newBal.ToString();
	}
}
