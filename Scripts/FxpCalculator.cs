using Godot;
using System;

/// <summary>
/// FXP CALCULATOR — Silicon Hearts: A Recipe for Tomorrow
/// 
/// WHAT IT DOES:
///   Calculates Flavor EXP (FXP) earned when a recipe is served to a customer,
///   using the approved four-part formula from the GDD:
///       FXP = class base × recipe-skill multiplier × cooking-quality multiplier × customer taste-grade multiplier
/// 
/// WHICH NODE TO ATTACH THIS TO:
///   A standalone Node (e.g., an Autoload singleton named "FxpCalculator"), or
///   a node in your recipe-creation/serving scene.
/// 
/// GDD REFERENCE:
///   See "Taste (Flavor EXP)" → "Agreed FXP formula" in your GDD.
/// 
/// BEGINNER NOTES:
///   - This is a PURE CALCULATOR: it takes inputs and returns a number.
///   - It does NOT save data, play sounds, or change scenes.
///   - All numbers match the GDD exactly so you can tune them later.
/// </summary>
public partial class FxpCalculator : Node
{
	// === CLASS BASE FXP (GDD: Snack 10 / Main 25 / Dessert 25 / Signature 40) ===
	public enum RecipeClass
	{
		Snack,
		Main,
		Dessert,
		Signature
	}

	private static readonly float[] ClassBaseFxp = { 10f, 25f, 25f, 40f };

	// === COOKING QUALITY MULTIPLIERS (GDD approved) ===
	public enum CookingQuality
	{
		Sloppy,   // 0.5
		Poor,     // 1.0
		Good,     // 1.25
		Great,    // 1.5
		Flawless  // 2.0
	}

	private static readonly float[] CookingQualityMultiplier = { 0.5f, 1.0f, 1.25f, 1.5f, 2.0f };

	// === CUSTOMER TASTE GRADE MULTIPLIERS (GDD approved) ===
	// Graded by the FIRST-EVER customer served for that recipe.
	public enum TasteGrade
	{
		S,   // ×10
		A,   // ×5
		B,   // ×3
		C,   // ×1
		D,   // ×0.5
		F    // ×0.1
	}

	private static readonly float[] TasteGradeMultiplier = { 10f, 5f, 3f, 1f, 0.5f, 0.1f };

	// =========================================================================
	// MAIN CALCULATION
	// =========================================================================

	/// <summary>
	/// Calculates total FXP for a served recipe.
	/// </summary>
	/// <param name="recipeClass">Snack, Main, Dessert, or Signature</param>
	/// <param name="recipeSkillMultiplier">Starts at 1.00, +0.02 per first B+ service, cap 1.50</param>
	/// <param name="cookingQuality">Sloppy / Poor / Good / Great / Flawless</param>
	/// <param name="tasteGrade">S / A / B / C / D / F (first-ever customer for this recipe)</param>
	/// <returns>Total FXP earned (float)</returns>
	public float CalculateFxp(
		RecipeClass recipeClass,
		float recipeSkillMultiplier,
		CookingQuality cookingQuality,
		TasteGrade tasteGrade)
	{
		// 1. Class base (from GDD table)
		float classBase = ClassBaseFxp[(int)recipeClass];

		// 2. Cooking quality multiplier
		float qualityMult = CookingQualityMultiplier[(int)cookingQuality];

		// 3. Customer taste grade multiplier
		float gradeMult = TasteGradeMultiplier[(int)tasteGrade];

		// 4. Four-part formula
		float fxp = classBase * recipeSkillMultiplier * qualityMult * gradeMult;

		GD.Print($"FXP calculated: {classBase} × {recipeSkillMultiplier} × {qualityMult} × {gradeMult} = {fxp}");
		return fxp;
	}

	/// <summary>
	/// Distributes FXP across a recipe's tagged core tastes.
	/// 
	/// GDD share table:
	///   1 tag : 100%
	///   2 tags: 55% / 45%
	///   3 tags: 40% / 35% / 25%
	///   4 tags: 35% / 30% / 20% / 15%
	///   5+ tags: top 4 by ingredient potency get shares above; extras get 0%
	///
	/// Tag order is locked by ingredient potency — the player cannot reorder tags.
	/// </summary>
	/// <param name="totalFxp">Total FXP from CalculateFxp()</param>
	/// <param name="tagCount">How many core tastes the recipe is tagged with (1–5+)</param>
	/// <returns>Array of FXP amounts per tag, in potency order</returns>
	public float[] DistributeFxpToTags(float totalFxp, int tagCount)
	{
		// Clamp tag count to what we have share tables for (5+ uses the 5-tag row)
		int index = System.Math.Clamp(tagCount - 1, 0, 4);

		float[][] shareTable = {
			new float[] { 1.00f },                                          // 1 tag
			new float[] { 0.55f, 0.45f },                                   // 2 tags
			new float[] { 0.40f, 0.35f, 0.25f },                            // 3 tags
			new float[] { 0.35f, 0.30f, 0.20f, 0.15f },                     // 4 tags
			new float[] { 0.35f, 0.30f, 0.20f, 0.15f }                      // 5+ tags (top 4 only)
		};

		float[] shares = shareTable[index];
		float[] result = new float[shares.Length];

		for (int i = 0; i < shares.Length; i++)
		{
			result[i] = totalFxp * shares[i];
		}

		GD.Print($"Distributed {totalFxp} FXP across {shares.Length} tag(s).");
		return result;
	}
}
