using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// RECIPE — Silicon Hearts: A Recipe for Tomorrow
/// 
/// WHAT IT DOES:
///   Holds data for a single recipe: name, class (Snack/Main/Dessert/Signature),
///   flavor tags, ingredients, and creation state.
///
///   Recipe classes (GDD class base FXP): Snack 10 / Main 25 / Dessert 25 / Signature 40.
///
/// WHICH NODE TO ATTACH THIS TO:
///   Usually not attached to a node — instantiate as a data object:
///       var recipe = new Recipe("Spicy Wontons", RecipeClass.Main, ...);
///
/// GDD REFERENCE:
///   See "Recipe Creation" and "Taste (Flavor EXP)" → "FXP distribution to core tastes".
/// 
/// BEGINNER NOTES:
///   - This is a plain data class (not a Node). Use `new Recipe(...)` to create one.
///   - IsDraft separates unfinished experiments from completed menu recipes.
///   - VersionHistory lets players return to earlier recipe versions.
/// </summary>
public partial class Recipe : RefCounted
{
	// === CORE TASTES (GDD: Sweet, Salty, Sour, Umami, Bitter) ===
	public enum CoreTaste
	{
		Sweet,
		Salty,
		Sour,
		Umami,
		Bitter
	}

	// === RECIPE CLASS (determines base FXP) ===
	public enum RecipeClass
	{
		Snack,    // base FXP 10
		Main,     // base FXP 25
		Dessert,  // base FXP 25
		Signature // base FXP 40
	}

	// === DATA ===
	public string Name { get; }
	public RecipeClass Class { get; }
	public List<CoreTaste> FlavorTags { get; }      // Core tastes this recipe is tagged with (order locked by potency)
	public List<string> Ingredients { get; }        // Ingredient names used
	public string Description { get; set; }

	// === STATE ===
	public bool IsDraft { get; private set; } = true;
	public bool IsCompleted { get; private set; } = false;
	public int Version { get; private set; } = 1;

	/// <summary>
	/// Past versions of this recipe (for version history).
	/// </summary>
	public List<Recipe> VersionHistory { get; } = new();

	public Recipe(string name, RecipeClass recipeClass, List<CoreTaste> flavorTags, List<string> ingredients, string description = "")
	{
		Name = name;
		Class = recipeClass;
		FlavorTags = new List<CoreTaste>(flavorTags);
		Ingredients = new List<string>(ingredients);
		Description = description;
	}

	/// <summary>
	/// Base FXP for this recipe's class (from GDD table).
	/// </summary>
	public int GetClassBaseFxp()
	{
		return Class switch
		{
			RecipeClass.Snack => 10,
			RecipeClass.Main => 25,
			RecipeClass.Dessert => 25,
			RecipeClass.Signature => 40,
			_ => 10
		};
	}

	/// <summary>
	/// Mark this recipe as complete (ready for restaurant service).
	/// Only completed recipes can be served to customers.
	/// Saves current version to history before advancing.
	/// </summary>
	public void Complete()
	{
		if (IsCompleted)
			return;

		// Save current draft to history before completing
		var snapshot = new Recipe(Name, Class, FlavorTags, Ingredients, Description)
		{
			Version = Version
		};
		VersionHistory.Add(snapshot);

		IsDraft = false;
		IsCompleted = true;
		GD.Print($"Recipe '{Name}' completed (v{Version}).");
	}

	/// <summary>
	/// Create a new version (draft) based on this recipe for experimentation.
	/// </summary>
	public Recipe CreateNewVersion()
	{
		var next = new Recipe(Name, Class, FlavorTags, Ingredients, Description)
		{
			Version = Version + 1,
			IsDraft = true
		};
		GD.Print($"Recipe '{Name}' — created draft v{next.Version}.");
		return next;
	}

	/// <summary>
	/// Update flavor tags (e.g., after adjusting seasoning during recipe creation).
	/// Tag order is locked by ingredient potency — player cannot reorder.
	/// </summary>
	public void SetFlavorTags(List<CoreTaste> newTags)
	{
		FlavorTags.Clear();
		FlavorTags.AddRange(newTags);
		GD.Print($"Recipe '{Name}' flavor tags updated ({FlavorTags.Count} tags).");
	}

	public override string ToString()
	{
		string status = IsDraft ? "Draft" : IsCompleted ? "Completed" : "Unknown";
		return $"{Name} ({Class}, v{Version}, {status})";
	}
}
