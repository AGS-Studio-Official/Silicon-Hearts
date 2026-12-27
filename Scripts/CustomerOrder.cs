using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// CUSTOMER ORDER — Silicon Hearts: A Recipe for Tomorrow
/// 
/// WHAT IT DOES:
///   Represents a single customer group's order during service.
///   Tracks what they ordered, how long they've waited, and whether they leave.
///
///   GDD rules:
///     - Customers order from the current menu.
///     - Customer groups vary in size (limited by connected table seats).
///     - Robots personally serve customers in Version 1.
///     - Customers can leave if they wait too long.
///     - No dine-and-dash.
/// 
/// WHICH NODE TO ATTACH THIS TO:
///   Attach to a customer group node (e.g., an Area2D at a table) during service.
/// 
/// BEGINNER NOTES:
///   - Use UpdateWaitingTime(delta) every frame while the customer is seated.
///   - HasLeft() tells you if the group gave up and left.
///   - Serve() marks the order as completed and triggers payment.
/// </summary>
public partial class CustomerOrder : Node
{
	// === SIGNALS ===
	[Signal] public delegate void OrderServedEventHandler(string groupName, int dishPriceCents);
	[Signal] public delegate void CustomerLeftEventHandler(string groupName);

	// === SETTINGS ===
	[Export] public string GroupName { get; set; } = "Customer Group";
	[Export] public int GroupSize { get; set; } = 1;
	[Export] public int DishPriceCents { get; set; } = 1000;   // $10.00
	[Export] public float MaxWaitMinutes { get; set; } = 15f;  // How long before they leave

	// === STATE ===
	private float _waitMinutes;
	private bool _isServed;
	private bool _hasLeft;

	public bool IsServed => _isServed;
	public bool HasLeft => _hasLeft;
	public float WaitMinutes => _waitMinutes;
	public float WaitPercent => _waitMinutes / MaxWaitMinutes; // 0 to 1+

	public override void _Ready()
	{
		GD.Print($"CustomerOrder: {GroupName} ({GroupSize} people) seated, ordering ${DishPriceCents / 100.0:F2}");
	}

	public override void _Process(double delta)
	{
		if (_isServed || _hasLeft)
			return;

		_waitMinutes += (float)delta;

		if (_waitMinutes >= MaxWaitMinutes)
		{
			_leave();
		}
	}

	/// <summary>
	/// Mark the order as served. Call this when the robots deliver the food.
	/// Returns the price in cents for FinanceManager to collect.
	/// </summary>
	public int Serve()
	{
		if (_isServed || _hasLeft)
			return 0;

		_isServed = true;
		GD.Print($"CustomerOrder: {GroupName} served — ${DishPriceCents / 100.0:F2} after {_waitMinutes:F1} min wait");
		EmitSignal(SignalName.OrderServed, GroupName, DishPriceCents);
		return DishPriceCents;
	}

	private void _leave()
	{
		_hasLeft = true;
		GD.Print($"CustomerOrder: {GroupName} left after waiting {_waitMinutes:F1} min (too long)");
		EmitSignal(SignalName.CustomerLeft, GroupName);
	}

	/// <summary>
	/// Call this from your restaurant rating system when a visit completes,
	/// so waiting time affects the "Waiting time" rating category.
	/// </summary>
	public float GetWaitingScore()
	{
		// 1.0 = served immediately, 0.0 = waited the maximum
		return System.Math.Clamp(1f - (_waitMinutes / MaxWaitMinutes), 0f, 1f);
	}
}
