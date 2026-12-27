using Godot;
using System;

/// <summary>
/// RESTAURANT RATING — Silicon Hearts: A Recipe for Tomorrow
/// 
/// WHAT IT DOES:
///   Tracks the five rating categories from the GDD and combines them into one
///   overall Restaurant Rating (out of 5 stars).
///
///   Weights (approved):
///     Food quality        23%
///     Service quality     23%
///     Waiting time        18%
///     Cleanliness         18%
///     Atmosphere & comfort 18%
///
/// WHICH NODE TO ATTACH THIS TO:
///   A standalone Node or Autoload singleton named "RestaurantRating".
/// 
/// GDD REFERENCE:
///   See "Orders, customer groups, and service" → "Restaurant Rating" in your GDD.
/// 
/// BEGINNER NOTES:
///   - Each category is 0–5 stars.
///   - Individual customer visits can nudge a category up or down.
///   - The overall rating is the weighted average of all five.
/// </summary>
public partial class RestaurantRating : Node
{
	// === SIGNALS ===
	[Signal] public delegate void RatingChangedEventHandler(float overallRating);
	[Signal] public delegate void CategoryChangedEventHandler(string category, float newValue);

	// === SETTINGS (weights must add to 1.0) ===
	private static readonly string[] CategoryNames = {
		"Food quality",
		"Service quality",
		"Waiting time",
		"Cleanliness",
		"Atmosphere and comfort"
	};

	private static readonly float[] CategoryWeights = { 0.23f, 0.23f, 0.18f, 0.18f, 0.18f };

	// === STATE (0 to 5 stars each) ===
	private float[] _categoryRatings = { 0f, 0f, 0f, 0f, 0f };

	public override void _Ready()
	{
		// GDD: "At the beginning of the game, the restaurant has 0/5 stars"
		for (int i = 0; i < _categoryRatings.Length; i++)
			_categoryRatings[i] = 0f;

		GD.Print("Restaurant Rating initialized at 0/5 stars across all categories.");
		EmitSignal(SignalName.RatingChanged, GetOverallRating());
	}

	// =========================================================================
	// READERS
	// =========================================================================

	/// <summary>
	/// Overall rating (0–5 stars), weighted by category.
	/// </summary>
	public float GetOverallRating()
	{
		float total = 0f;
		for (int i = 0; i < _categoryRatings.Length; i++)
			total += _categoryRatings[i] * CategoryWeights[i];
		return total;
	}

	/// <summary>
	/// Get a single category rating by index (0–4).
	/// </summary>
	public float GetCategoryRating(int index)
	{
		if (index < 0 || index >= _categoryRatings.Length)
			return 0f;
		return _categoryRatings[index];
	}

	/// <summary>
	/// Get a single category rating by name.
	/// </summary>
	public float GetCategoryRating(string categoryName)
	{
		for (int i = 0; i < CategoryNames.Length; i++)
		{
			if (CategoryNames[i].Equals(categoryName, System.StringComparison.OrdinalIgnoreCase))
				return _categoryRatings[i];
		}
		return 0f;
	}

	/// <summary>
	/// Star string for display, e.g. "3.5 ★".
	/// </summary>
	public string GetOverallRatingString()
	{
		return $"{GetOverallRating():F1} / 5 ★";
	}

	// =========================================================================
	// UPDATERS (called when customers leave, food is served, etc.)
	// =========================================================================

	/// <summary>
	/// Adjust a category rating by a small amount.
	/// Positive = good experience, negative = bad experience.
	/// Automatically clamped between 0 and 5.
	/// </summary>
	public void AdjustCategory(int index, float amount)
	{
		if (index < 0 || index >= _categoryRatings.Length)
			return;

		_categoryRatings[index] += amount;
		_categoryRatings[index] = System.Math.Clamp(_categoryRatings[index], 0f, 5f);

		GD.Print($"{CategoryNames[index]}: {_categoryRatings[index]:F1} / 5");
		EmitSignal(SignalName.CategoryChanged, CategoryNames[index], _categoryRatings[index]);
		EmitSignal(SignalName.RatingChanged, GetOverallRating());
	}

	/// <summary>
	/// Convenience: adjust by category name.
	/// </summary>
	public void AdjustCategory(string categoryName, float amount)
	{
		for (int i = 0; i < CategoryNames.Length; i++)
		{
			if (CategoryNames[i].Equals(categoryName, System.StringComparison.OrdinalIgnoreCase))
			{
				AdjustCategory(i, amount);
				return;
			}
		}
		GD.Print($"RestaurantRating: unknown category '{categoryName}'");
	}

	/// <summary>
	/// Record a completed customer visit. Each category gets a small nudge
	/// based on how that visit went.
	/// </summary>
	public void RecordCustomerVisit(float foodQuality, float serviceQuality, float waitingTime, float cleanliness, float atmosphere)
	{
		AdjustCategory(0, foodQuality);
		AdjustCategory(1, serviceQuality);
		AdjustCategory(2, waitingTime);
		AdjustCategory(3, cleanliness);
		AdjustCategory(4, atmosphere);

		GD.Print($"Visit recorded. Overall rating: {GetOverallRating():F1} / 5");
	}
}
