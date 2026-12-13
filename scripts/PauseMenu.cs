using Godot;
using System;

public partial class PauseMenu : CanvasLayer
{
	private Control _menu;
	private Button _resumeButton;
	private HSlider _sensitivitySlider;
	private Label _sensitivityLabel;

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;
		_menu = GetNode<Control>("Menu");
		_resumeButton = GetNode<Button>("Menu/CenterContainer/PanelContainer/VBoxContainer/ResumeButton");
		_sensitivitySlider = GetNode<HSlider>("Menu/CenterContainer/PanelContainer/VBoxContainer/SensitivitySlider");
		_sensitivityLabel = GetNode<Label>("Menu/CenterContainer/PanelContainer/VBoxContainer/SensitivityLabel");

		Player player = GetCurrentPlayer();
		if (player != null)
		{
			_sensitivitySlider.Value = player.mouseSens;
			_sensitivityLabel.Text = $"Mouse sensitivity: {player.mouseSens:0.0000}";
		}
	}

	public override void _Input(InputEvent @event)
	{
		if (!(@event is InputEventKey keyEvent) ||
			keyEvent.Keycode != Key.Escape ||
			!keyEvent.Pressed ||
			keyEvent.Echo)
		{
			return;
		}

		if (interaction_logic.isPlaying)
		{
			GetViewport().SetInputAsHandled();
			return;
		}

		if (GetTree().Paused)
		{
			ResumeGame();
		}
		else
		{
			PauseGame();
		}

		GetViewport().SetInputAsHandled();
	}

	private void OnSensitivityChanged(double value)
	{
		_sensitivityLabel.Text = $"Mouse sensitivity: {value:0.0000}";

		Player player = GetCurrentPlayer();
		if (player != null)
		{
			player.mouseSens = (float)value;
		}
	}

	private Player GetCurrentPlayer()
	{
		Node currentScene = GetTree().CurrentScene;
		if (currentScene == null)
		{
			return null;
		}

		return currentScene.GetNodeOrNull<Player>("Player/CharacterBody3D");
	}

	private void PauseGame()
	{
		Player player = GetCurrentPlayer();
		if (player != null)
		{
			_sensitivitySlider.Value = player.mouseSens;
			_sensitivityLabel.Text = $"Mouse sensitivity: {player.mouseSens:0.0000}";
		}

		_menu.Visible = true;
		GetTree().Paused = true;
		Input.MouseMode = Input.MouseModeEnum.Visible;
		_resumeButton.GrabFocus();
	}

	private void ResumeGame()
	{
		GetTree().Paused = false;
		_menu.Visible = false;
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	private void RestartGame()
	{
		interaction_logic.isPlaying = false;
		GetTree().Paused = false;
		GetTree().ReloadCurrentScene();
	}

	private void QuitGame()
	{
		GetTree().Quit();
	}
}
