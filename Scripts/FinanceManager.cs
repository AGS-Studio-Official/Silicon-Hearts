using Godot;
using System;

/// <summary>
/// FINANCE MANAGER — Silicon Hearts: A Recipe for Tomorrow
/// 
/// WHAT IT DOES:
///   Tracks money, income, expenses, and debt for the restaurant.
///   
///   GDD values:
///     Starting money: $500,000 ($250,000 per person)
///     Income: dish sales + tips (5–15% of dish total, scaled by service quality)
///     Expenses: ingredients, electricity ($5/item), gas ($3/item), water ($4/gallon), upgrades
///     Pricing: (ingredient cost + skill level) × 1.5 markup, player sets final price
///     Game over: debt reaches -$3,000 (soft bankruptcy allowed above that)
/// 
/// WHICH NODE TO ATTACH THIS TO:
///   An Autoload singleton named "FinanceManager".
/// 
/// GDD REFERENCE:
///   See "Finance (Version 1)" in your GDD.
/// 
/// BEGINNER NOTES:
///   - Money is stored as cents (long) to avoid floating-point rounding errors.
///   - All methods return the new balance so other scripts can react.
/// </summary>
public partial class FinanceManager : Node
{
	// === SIGNALS ===
	[Signal] public delegate void MoneyChangedEventHandler(long newBalanceCents);
	[Signal] public delegate void DebtWarningEventHandler(long debtCents);
	[Signal] public delegate void GameOverEventHandler();

	// === SETTINGS ===
	[Export] public long StartingMoneyCents { get; set; } = 500_000_00; // $500,000 in cents
	[Export] public long GameOverDebtCents { get; set; } = -3_000_00;   // -$3,000 in cents
	[Export] public float TipPercentMin { get; set; } = 0.05f;          // 5%
	[Export] public float TipPercentMax { get; set; } = 0.15f;          // 15%

	// === STATE ===
	private long _balanceCents;

	public long BalanceCents => _balanceCents;
	public double BalanceDollars => _balanceCents / 100.0;
	public bool IsInDebt => _balanceCents < 0;
	public bool IsGameOver => _balanceCents <= GameOverDebtCents;

	public override void _Ready()
	{
		_balanceCents = StartingMoneyCents;
		GD.Print($"FinanceManager: Starting balance ${BalanceDollars:F2}");
		EmitSignal(SignalName.MoneyChanged, _balanceCents);
	}

	// =========================================================================
	// INCOME
	// =========================================================================

	/// <summary>
	/// Add money from selling a dish.
	/// </summary>
	public void AddDishSales(long priceCents)
	{
		if (priceCents < 0) return;
		_balanceCents += priceCents;
		GD.Print($"Income: +${priceCents / 100.0:F2} (dish sales)");
		EmitSignal(SignalName.MoneyChanged, _balanceCents);
		CheckGameOver();
	}

	/// <summary>
	/// Add a tip. Tip is 5–15% of dish total, scaled by service quality (0–1).
	/// </summary>
	public void AddTip(long dishTotalCents, float serviceQuality0To1)
	{
		if (dishTotalCents <= 0) return;

		// Clamp service quality to 0–1
		serviceQuality0To1 = System.Math.Clamp(serviceQuality0To1, 0f, 1f);

		// Interpolate tip percent between min and max based on service quality
		float tipPercent = TipPercentMin + (TipPercentMax - TipPercentMin) * serviceQuality0To1;
		long tipCents = (long)(dishTotalCents * tipPercent);

		_balanceCents += tipCents;
		GD.Print($"Income: +${tipCents / 100.0:F2} (tip at {tipPercent:P0})");
		EmitSignal(SignalName.MoneyChanged, _balanceCents);
		CheckGameOver();
	}

	// =========================================================================
	// EXPENSES
	// =========================================================================

	/// <summary>
	/// Spend money on ingredients.
	/// </summary>
	public void SpendIngredients(long costCents)
	{
		SpendMoney(costCents, "ingredients");
	}

	/// <summary>
	/// Spend money on electricity: $5 per electric item.
	/// </summary>
	public void SpendElectricity(int itemCount)
	{
		long costCents = itemCount * 500; // $5.00 in cents
		SpendMoney(costCents, "electricity");
	}

	/// <summary>
	/// Spend money on gas: $3 per gas item.
	/// </summary>
	public void SpendGas(int itemCount)
	{
		long costCents = itemCount * 300; // $3.00 in cents
		SpendMoney(costCents, "gas");
	}

	/// <summary>
	/// Spend money on water: $4 per gallon.
	/// </summary>
	public void SpendWater(int gallons)
	{
		long costCents = gallons * 400; // $4.00 in cents
		SpendMoney(costCents, "water");
	}

	/// <summary>
	/// Spend money on upgrades / customization.
	/// </summary>
	public void SpendUpgrade(long costCents)
	{
		SpendMoney(costCents, "upgrade");
	}

	// =========================================================================
	// PRICING HELPER (GDD formula)
	// =========================================================================

	/// <summary>
	/// Calculate the recommended base price for a dish using the GDD formula:
	///   (ingredient cost + skill level) × 1.5 markup
	///
	/// The player sets the final price based on this recommendation.
	/// Returns price in cents.
	/// </summary>
	public long CalculateRecommendedPrice(long ingredientCostCents, float skillLevel)
	{
		float basePrice = (ingredientCostCents / 100.0f + skillLevel) * 1.5f;
		return (long)(basePrice * 100f);
	}

	// =========================================================================
	// INTERNAL
	// =========================================================================

	private void SpendMoney(long costCents, string reason)
	{
		if (costCents <= 0) return;

		_balanceCents -= costCents;
		GD.Print($"Expense: -${costCents / 100.0:F2} ({reason})");
		EmitSignal(SignalName.MoneyChanged, _balanceCents);

		// Debt warning when going negative
		if (_balanceCents < 0)
			EmitSignal(SignalName.DebtWarning, _balanceCents);

		CheckGameOver();
	}

	private void CheckGameOver()
	{
		if (_balanceCents <= GameOverDebtCents)
		{
			GD.Print("GAME OVER: Debt reached -$3,000");
			EmitSignal(SignalName.GameOver);
		}
	}

	/// <summary>
	/// Format balance as a dollar string, e.g. "$50,000.00".
	/// </summary>
	public string FormatBalance()
	{
		bool negative = _balanceCents < 0;
		long abs = System.Math.Abs(_balanceCents);
		return $"{(negative ? "-" : "")}${abs / 100.0:F2}";
	}
}
