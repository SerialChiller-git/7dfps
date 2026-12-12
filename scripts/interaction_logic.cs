using Godot;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public partial class interaction_logic : Area3D
{
	// Called when the node enters the scene tree for the first time.

	[Export] public Node3D interactionLabel;
	public override void _Ready()
	{
		
	}

	private void OnBodyEntered(Node3D body)
	{
		if(body is Player)
		{
			GD.Print("Player entered");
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
		
	}
}
