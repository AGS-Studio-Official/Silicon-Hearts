using Godot;
using System;

/// <summary>
/// VIDEO FINISHED SCENE SWITCHER WITH FADE
///
/// When the VideoStreamPlayer finishes playing, fades to black,
/// waits, then switches to a different scene.
///
/// HOW TO USE:
///   1. Add this script to your VideoStreamPlayer node.
///   2. In the Inspector, set "Next Scene" to the .tscn you want to load.
///   3. Make sure Autoplay is ON (or call Play() somewhere else).
/// </summary>

/// NOTE: Hack Club & Hack Club Moderators & reviewers, this code has been created with AI.

public partial class MadeWithVideoTimer : VideoStreamPlayer
{
	// --- Settings you can change in the Inspector ---

	/// The scene to load after the video ends.
	[Export] public string NextScenePath { get; set; } = "res://Scenes/Title/title_screen.tscn";

	/// Turn this off if you want to disable the scene switch temporarily.
	[Export] public bool SwitchOnFinished { get; set; } = true;

	/// Seconds to fade from transparent to black.
	[Export] public float FadeDuration { get; set; } = 1.5f;

	/// Seconds to hold black before switching scenes.
	[Export] public float HoldBlackDuration { get; set; } = 1.0f;

	// --- Internal ---

	private bool _hasSwitched;
	private ColorRect _fadeRect;
	private Tween _tween;

	public override void _Ready()
	{
		Finished += OnVideoFinished;

		// add_child() can't run during _Ready while the tree is still setting up,
		// so defer it to the next frame.
		CallDeferred(nameof(CreateFadeRect));

		GD.Print("[VideoFinishedSceneSwitcher] Ready. Will fade to black, then switch to " + NextScenePath);
	}

	private void CreateFadeRect()
	{
		_fadeRect = new ColorRect();
		_fadeRect.Color = Colors.Black;
		_fadeRect.Modulate = new Color(0, 0, 0, 0); // start fully transparent
		_fadeRect.Size = GetViewportRect().Size; // cover whole screen
		// Pin to all four edges so it covers the whole screen.
		_fadeRect.AnchorLeft = 0;
		_fadeRect.AnchorTop = 0;
		_fadeRect.AnchorRight = 1;
		_fadeRect.AnchorBottom = 1;
		_fadeRect.MouseFilter = Control.MouseFilterEnum.Ignore; // don't block input

		// Add to the root of the tree so it's drawn on top of everything.
		GetTree().Root.AddChild(_fadeRect);
	}

	/// <summary>
	/// Runs automatically when the video finishes playing.
	/// </summary>
	private void OnVideoFinished()
	{
		if (_hasSwitched || !SwitchOnFinished)
			return;

		_hasSwitched = true;

		GD.Print("[VideoFinishedSceneSwitcher] Video finished! Fading to black...");

		// Fade to black -> hold black -> switch scene.
		_tween = CreateTween();
		_tween.TweenProperty(_fadeRect, "modulate:a", 1.0, FadeDuration);
		_tween.TweenInterval(HoldBlackDuration);
		_tween.TweenCallback(Callable.From(() =>
		{
			// Remove the fade overlay before switching so it doesn't linger in the new scene.
			_fadeRect?.QueueFree();

			GD.Print("[VideoFinishedSceneSwitcher] Changing scene to: " + NextScenePath);
			GetTree().ChangeSceneToFile(NextScenePath);
		}));
	}
}
