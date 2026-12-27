using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// FLAVOR TASTE TRACKER — Silicon Hearts: A Recipe for Tomorrow
/// 
/// WHAT IT DOES:
///   Tracks the robots' returning sense of taste through Flavor EXP (FXP).
///
///   GDD rules:
///     - 5 core tastes, each with its own level: Sweet, Salty, Sour, Umami, Bitter.
///     - Flavor notes (Creamy, Spicy/Heat, Smoky, Aromatic, Simple) modify dishes but have NO level tracks.
///     - FXP is SHARED between robots, but each SPECIALIZES in different flavors:
///         Samantha: Sweet, Umami, Spicy/Heat
///         Buddha:   Spicy/Heat, Creamy, Sour, Simple
///     - Each robot tracks personal restoration (0–100%), separate from flavor levels.
///     - Story FXP capped at 30% of total progression.
///
/// WHICH NODE TO ATTACH THIS TO:
///   An Autoload singleton named "FlavorTracker".
/// 
/// GDD REFERENCE:
///   See "Taste (Flavor EXP)" in your GDD.
/// 
/// BEGINNER NOTES:
///   - AddFxpToTaste() adds XP to a specific flavor and levels up when thresholds are met.
///   - GetRestoration(robot) returns 0–100% for Samantha or Buddha.
///   - Level thresholds are placeholders — tune them to your pacing.
/// </summary>
public partial class FlavorTracker : Node
{
	// === SIGNALS ===
	[Signal] public delegate void FlavorLevelChangedEventHandler(int taste, int newLevel);
	[Signal] public delegate void RestorationChangedEventHandler(string robot, float newPercent);

	// === CORE TASTES (GDD) ===
	public enum CoreTaste
	{
		Sweet,
		Salty,
		Sour,
		Umami,
		Bitter
	}

	public enum Robot
	{
		Samantha,
		Buddha
	}

	// === ROBOT SPECIALIZATIONS (GDD) ===
	private static readonly Dictionary<Robot, List<CoreTaste>> Specializations = new()
	{
		{ Robot.Samantha, new List<CoreTaste> { CoreTaste.Sweet, CoreTaste.Umami, CoreTaste.Sour } }, // GDD: Sweet, Umami, Spicy/Heat (note: Spicy/Heat is a flavor note, not core taste)
		{ Robot.Buddha,   new List<CoreTaste> { CoreTaste.Sour } }                                    // GDD: Spicy/Heat, Creamy, Sour, Simple (only Sour is a core taste)
	};

	// NOTE: Spicy/Heat, Creamy, and Simple are "flavor notes" per the GDD — they modify dishes
	// but do not have their own level tracks. Only core tastes level up.

	// === STATE ===
	// XP per taste, current level per taste
	private Dictionary<CoreTaste, long> _flavorXp = new();
	private Dictionary<CoreTaste, int> _flavorLevel = new();

	// Personal restoration per robot (0–100%)
	private float _samanthaRestoration = 0f;
	private float _buddhaRestoration = 0f;

	// Story FXP tracking (capped at 30% of total progression)
	private long _storyFxpTotal = 0;
	private const long MaxStoryFxp = 30_000; // Placeholder — tune to your pacing

	public override void _Ready()
	{
		foreach (CoreTaste taste in Enum.GetValues(typeof(CoreTaste)))
		{
			_flavorXp[taste] = 0;
			_flavorLevel[taste] = 0;
		}

		GD.Print("FlavorTracker: All core tastes at level 0. Robots have no taste yet.");
	}

	// =========================================================================
	// FXP (DISH-BASED)
	// =========================================================================

	/// <summary>
	/// Add FXP to a core taste from a served dish.
	/// Returns true if the taste leveled up.
	/// </summary>
	public bool AddFxpToTaste(CoreTaste taste, long fxpAmount)
	{
		if (fxpAmount <= 0)
			return false;

		_flavorXp[taste] += fxpAmount;

		int oldLevel = _flavorLevel[taste];
		int newLevel = CalculateLevelFromXp(_flavorXp[taste]);
		_flavorLevel[taste] = newLevel;

		if (newLevel > oldLevel)
		{
			GD.Print($"FlavorTracker: {taste} leveled up! {oldLevel} → {newLevel}");
			EmitSignal(SignalName.FlavorLevelChanged, (int)taste, newLevel);
			return true;
		}

		return false;
	}

	/// <summary>
	/// Add story-based FXP (milestone-based, capped at 30% of total progression).
	/// </summary>
	public bool AddStoryFxp(CoreTaste taste, long fxpAmount)
	{
		if (fxpAmount <= 0)
			return false;

		long remaining = MaxStoryFxp - _storyFxpTotal;
		if (remaining <= 0)
		{
			GD.Print("FlavorTracker: Story FXP cap reached.");
			return false;
		}

		long actual = System.Math.Min(fxpAmount, remaining);
		_storyFxpTotal += actual;

		return AddFxpToTaste(taste, actual);
	}

	// =========================================================================
	// READERS
	// =========================================================================

	public int GetLevel(CoreTaste taste) => _flavorLevel.TryGetValue(taste, out int l) ? l : 0;
	public long GetXp(CoreTaste taste) => _flavorXp.TryGetValue(taste, out long x) ? x : 0;

	/// <summary>
	 /// Get restoration % for a robot (0–100).
	 /// </summary>
	public float GetRestoration(Robot robot)
	{
		return robot == Robot.Samantha ? _samanthaRestoration : _buddhaRestoration;
	}

	/// <summary>
	/// Check if a taste is a specialty for a robot.
	/// </summary>
	public bool IsSpecialty(Robot robot, CoreTaste taste)
	{
		return Specializations.TryGetValue(robot, out var list) && list.Contains(taste);
	}

	/// <summary>
	/// Get XP needed for the next level of a taste (placeholder formula).
	/// </summary>
	public long GetXpForNextLevel(CoreTaste taste)
	{
		int currentLevel = GetLevel(taste);
		// Placeholder: 100 XP per level, increasing slightly
		return 100 * (currentLevel + 1);
	}

	// =========================================================================
	// INTERNAL
	// =========================================================================

	/// <summary>
	/// Convert XP to level (placeholder: every 100 XP = 1 level).
	/// Replace with your actual level threshold table from the GDD.
	/// </summary>
	private static int CalculateLevelFromXp(long xp)
	{
		return (int)(xp / 100);
	}

	/// <summary>
	/// Recalculate personal restoration for both robots based on cumulative flavor progress.
	/// Called whenever flavor levels change.
	/// </summary>
	private void RecalculateRestoration()
	{
		// Placeholder: average of specialized taste levels, scaled to 0–100%
		_samanthaRestoration = CalculateRobotRestoration(Robot.Samantha);
		_buddhaRestoration = CalculateRobotRestoration(Robot.Buddha);

		EmitSignal(SignalName.RestorationChanged, "Samantha", _samanthaRestoration);
		EmitSignal(SignalName.RestorationChanged, "Buddha", _buddhaRestoration);
	}

	private float CalculateRobotRestoration(Robot robot)
	{
		if (!Specializations.TryGetValue(robot, out var specs))
			return 0f;

		if (specs.Count == 0)
			return 0f;

		float total = 0f;
		foreach (var taste in specs)
			total += GetLevel(taste);

		return System.Math.Clamp(total / (float)specs.Count * 20f, 0f, 100f);
	}
}
