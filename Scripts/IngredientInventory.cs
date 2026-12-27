using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// INGREDIENT INVENTORY — Silicon Hearts: A Recipe for Tomorrow
/// 
/// WHAT IT DOES:
///   Tracks ingredient quantities sourced from the farm, supermarket, and specialty stores.
///   The farm is open 24/7 (connected to your house/restaurant), supermarket 7 AM–8 PM,
///   specialty stores have varying hours.
///
/// WHICH NODE TO ATTACH THIS TO:
///   A standalone Node or Autoload singleton named "IngredientInventory".
/// 
/// GDD REFERENCE:
///   See "Restaurant Management" → ingredient sourcing, and "Core Gameplay Loop" → morning/prep phases.
/// 
/// BEGINNER NOTES:
///   - Ingredients are stored in a Dictionary keyed by ingredient name.
///   - HasEnough() lets recipes check if ingredients are available before cooking.
///   - Consume() removes ingredients when a dish is made.
/// </summary>
public partial class IngredientInventory : Node
{
	// === SIGNALS ===
	[Signal] public delegate void StockChangedEventHandler(string ingredient, int newQuantity);
	[Signal] public delegate void OutOfStockEventHandler(string ingredient);

	// === STATE ===
	// Key = ingredient name, Value = quantity
	private Dictionary<string, int> _stock = new();

	/// <summary>
	/// Add ingredients (e.g., after shopping at the farm or supermarket).
	/// </summary>
	public void AddStock(string ingredient, int quantity)
	{
		if (quantity <= 0) return;

		if (!_stock.ContainsKey(ingredient))
			_stock[ingredient] = 0;

		_stock[ingredient] += quantity;

		GD.Print($"Inventory: +{quantity} {ingredient} (now {_stock[ingredient]})");
		EmitSignal(SignalName.StockChanged, ingredient, _stock[ingredient]);
	}

	/// <summary>
	/// Remove ingredients when cooking a dish.
	/// Returns true if there was enough stock and ingredients were consumed.
	/// </summary>
	public bool Consume(string ingredient, int quantity)
	{
		if (quantity <= 0) return true;

		int current = GetQuantity(ingredient);
		if (current < quantity)
		{
			GD.Print($"Inventory: not enough {ingredient} (have {current}, need {quantity})");
			EmitSignal(SignalName.OutOfStock, ingredient);
			return false;
		}

		_stock[ingredient] = current - quantity;
		GD.Print($"Inventory: -{quantity} {ingredient} (now {_stock[ingredient]})");
		EmitSignal(SignalName.StockChanged, ingredient, _stock[ingredient]);
		return true;
	}

	/// <summary>
	/// Try to consume multiple ingredients at once (for a full recipe).
	/// Returns true only if ALL ingredients are available.
	/// </summary>
	public bool ConsumeMultiple(List<(string ingredient, int quantity)> required)
	{
		// First, check we have enough of everything
		foreach (var (ingredient, quantity) in required)
		{
			if (GetQuantity(ingredient) < quantity)
			{
				GD.Print($"Inventory: cannot craft — missing {ingredient}");
				return false;
			}
		}

		// All available — consume them
		foreach (var (ingredient, quantity) in required)
			Consume(ingredient, quantity);

		return true;
	}

	/// <summary>
	/// Get current quantity of an ingredient (0 if not tracked yet).
	/// </summary>
	public int GetQuantity(string ingredient)
	{
		return _stock.TryGetValue(ingredient, out int q) ? q : 0;
	}

	/// <summary>
	/// Check if we have enough of an ingredient.
	/// </summary>
	public bool HasEnough(string ingredient, int quantity)
	{
		return GetQuantity(ingredient) >= quantity;
	}

	/// <summary>
	/// List all ingredients and quantities (for UI display).
	/// </summary>
	public List<string> GetStockList()
	{
		var list = new List<string>();
		foreach (var kvp in _stock)
			list.Add($"{kvp.Key}: {kvp.Value}");
		return list;
	}

	/// <summary>
	/// Restock a full set of starting ingredients (call once at game start).
	/// </summary>
	public void SeedStartingIngredients()
	{
		// Example starting pantry — adjust to match your game's initial ingredient selection
		AddStock("Flour", 50);
		AddStock("Eggs", 30);
		AddStock("Milk", 20);
		AddStock("Salt", 100);
		AddStock("Sugar", 60);
		GD.Print("Inventory: seeded starting ingredients.");
	}
}
