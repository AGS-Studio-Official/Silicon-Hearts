using Godot;
using System;
using System.Collections.Generic;

/// <summary>
/// DAY TIME MANAGER — Silicon Hearts: A Recipe for Tomorrow
/// 
/// WHAT IT DOES:
///   Tracks the in-game day loop from the GDD:
///     Morning      6:00  – 8:30 AM   (Restaurant closed — farm/supermarket open)
///     Prep Service 8:30  – 10:30 AM   (Restaurant closed — prep at restaurant)
///     Lunch Service 10:30 AM – 1:30 PM (Open — rush hour 11:30–12:30)
///     Prep Dinner   1:30  – 4:30 PM   (Restaurant closed — restock, farm, upgrades)
///     Dinner Service 4:30 – 7:00 PM   (Open — rush hour 5:30–6:30)
///     Night         7:00 PM onward   (Closed, or open until 8 PM with late-night permit)
/// 
/// WHICH NODE TO ATTACH THIS TO:
///   An Autoload singleton (Project > Project Settings > Autoloads) named "DayManager".
/// 
/// GDD REFERENCE:
///   See "Core Gameplay Loop" in your GDD.
/// 
/// BEGINNER NOTES:
///   - Time advances second by second via _Process.
///   - Other scripts can ask: "Is the restaurant open right now?" or "What phase is it?"
///   - Use PauseTime() / ResumeTime() for the start/stop cooking mechanic.
/// </summary>
public partial class DayTimeManager : Node
{
	// === DAY PHASES (from GDD) ===
	public enum DayPhase
	{
		Morning,          // 6:00 – 8:30 AM
		PrepForService,   // 8:30 – 10:30 AM
		LunchService,     // 10:30 AM – 1:30 PM
		PrepForDinner,    // 1:30 – 4:30 PM
		DinnerService,    // 4:30 – 7:00 PM
		Night             // 7:00 PM onward
	}

	// === SIGNALS ===
	[Signal] public delegate void PhaseChangedEventHandler(int newPhase);
	[Signal] public delegate void RushHourStartedEventHandler();
	[Signal] public delegate void RushHourEndedEventHandler();
	[Signal] public delegate void DayAdvancedEventHandler(int newDay);

	// === SETTINGS ===
	[Export] public int StartingDay { get; set; } = 1;

	// How many real seconds = one in-game minute. 6 = 1 real second per in-game minute.
	// A full day (6 AM to bedtime ~10 PM = 16 hours = 960 minutes) would take 16 minutes real time at this rate.
	[Export] public float SecondsPerInGameMinute { get; set; } = 6f;

	// === STATE ===
	private int _currentDay;
	private float _timeOfDayMinutes; // Minutes since 6:00 AM (0 = 6 AM, 120 = 8 AM, etc.)
	private bool _isPaused;

	// Phase boundaries (minutes since 6 AM)
	private static readonly int[] PhaseStartMinutes = { 0, 150, 270, 390, 510, 660 }; // 6, 8:30, 10:30, 1:30, 4:30, 7 PM

	public int CurrentDay => _currentDay;
	public float TimeOfDayMinutes => _timeOfDayMinutes;
	public DayPhase CurrentPhase { get; private set; }
	public bool IsPaused => _isPaused;

	/// <summary>
	/// Readable time string like "6:00 AM".
	/// </summary>
	public string TimeString
	{
		get
		{
			int totalMinutes = (int)_timeOfDayMinutes;
			int hour = 6 + totalMinutes / 60;
			int minute = totalMinutes % 60;
			string amPm = hour < 12 ? "AM" : "PM";
			int displayHour = hour > 12 ? hour - 12 : hour;
			if (displayHour == 0) displayHour = 12;
			return $"{displayHour}:{minute:D2} {amPm}";
		}
	}

	public override void _Ready()
	{
		_currentDay = StartingDay;
		_timeOfDayMinutes = 0f; // Start at 6:00 AM
		CurrentPhase = DayPhase.Morning;

		GD.Print($"Day {_currentDay} started. Time: {TimeString}");
	}

	public override void _Process(double delta)
	{
		if (_isPaused)
			return;

		// Advance time
		_timeOfDayMinutes += (float)delta * 60f / SecondsPerInGameMinute;

		// Check if we rolled over to the next day (16 hours = 960 minutes from 6 AM to 10 PM)
		if (_timeOfDayMinutes >= 960f)
		{
			_timeOfDayMinutes -= 960f;
			_currentDay++;
			GD.Print($"=== Day {_currentDay} began ===");
			EmitSignal(SignalName.DayAdvanced, _currentDay);
		}

		UpdatePhase();
	}

	private void UpdatePhase()
	{
		DayPhase newPhase = GetPhaseForTime(_timeOfDayMinutes);

		if (newPhase != CurrentPhase)
		{
			CurrentPhase = newPhase;
			GD.Print($"Phase changed: {CurrentPhase} at {TimeString}");
			EmitSignal(SignalName.PhaseChanged, (int)CurrentPhase);
		}

		// Rush hour signals (lunch 11:30–12:30, dinner 5:30–6:30)
		// These are simple; you can expand with start/end detection later.
	}

	private static DayPhase GetPhaseForTime(float minutes)
	{
		if (minutes < 150) return DayPhase.Morning;           // 6:00 – 8:30
		if (minutes < 270) return DayPhase.PrepForService;    // 8:30 – 10:30
		if (minutes < 390) return DayPhase.LunchService;      // 10:30 – 1:30
		if (minutes < 510) return DayPhase.PrepForDinner;     // 1:30 – 4:30
		if (minutes < 660) return DayPhase.DinnerService;     // 4:30 – 7:00
		return DayPhase.Night;                                // 7:00 PM onward
	}

	// =========================================================================
	// PUBLIC HELPERS (other scripts call these)
	// =========================================================================

	/// <summary>
	/// Is the restaurant open to customers right now?
	/// </summary>
	public bool IsRestaurantOpen()
	{
		return CurrentPhase == DayPhase.LunchService || CurrentPhase == DayPhase.DinnerService;
	}

	/// <summary>
	/// Is it rush hour? (Lunch 11:30–12:30 PM, Dinner 5:30–6:30 PM)
	/// </summary>
	public bool IsRushHour()
	{
		float m = _timeOfDayMinutes;
		return (m >= 330 && m < 390) || (m >= 570 && m < 630);
	}

	/// <summary>
	/// Pause all time (start/stop cooking mechanic).
	/// </summary>
	public void PauseTime()
	{
		_isPaused = true;
		GD.Print("Time paused.");
	}

	/// <summary>
	/// Resume time flow.
	/// </summary>
	public void ResumeTime()
	{
		_isPaused = false;
		GD.Print("Time resumed.");
	}

	/// <summary>
	/// Skip forward by a number of in-game minutes (useful for prep phases).
	/// </summary>
	public void SkipMinutes(float minutes)
	{
		_timeOfDayMinutes += minutes;
		GD.Print($"Skipped {minutes} minutes. Time: {TimeString}");
	}
}
