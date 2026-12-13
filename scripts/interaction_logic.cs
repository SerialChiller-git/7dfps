using Godot;
using Microsoft.VisualBasic;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public partial class interaction_logic : Area3D
{
	// Called when the node enters the scene tree for the first time.

	[Export] public Node3D interactionLabel;
	private Label3D _label;

	public static bool isPlaying = false;
	private static bool hasHeardDialogue = false;

	private readonly string[] _lines =
	{
		"You know why you are here, don't you?",
		"Playing dumb huh?",
		"You are here because of your debt",
		"I am just here to help",
		"If you can win my game I will pay you",
		"Ready? E = Ready    Q = I need more time"
	};

	private bool isChoiceShowing = false;
	private int step = 0;

	public override void _Ready()
	{
		_label = interactionLabel.GetNode<Label3D>("Labeli");
	}

	private void OnBodyEntered(Node3D body)
	{
		if(body is Player && !isPlaying)
		{
			GD.Print("Player entered");
			if (hasHeardDialogue)
			{
				_label.Text = _lines[_lines.Length - 1];
				isChoiceShowing = true;
			}
			interactionLabel.Visible = true;
		}
	}

	private void OnBodyExit(Node3D body)
	{
		if(body is Player)
		{
			interactionLabel.Visible = false;
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{	
		if(interactionLabel.Visible == false)
		{
			return;
		}




		if(!isPlaying && !isChoiceShowing &&Input.IsActionJustPressed("interact"))
		{
			_label.Text = _lines[step++];
			if(step == _lines.Length)
			{
				isChoiceShowing = true;
				hasHeardDialogue = true;
			}
		}
		else if(!isPlaying && isChoiceShowing && Input.IsActionJustPressed("interact"))
		{
			GD.Print("Ready selected");
			isPlaying = true;
			interactionLabel.Visible = false;
		}
		else if (!isPlaying && isChoiceShowing && Input.IsActionJustPressed("later"))
		{
			GD.Print("Later selected");
			interactionLabel.Visible = false;
		}
	}
}
