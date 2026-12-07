using Godot;
using System;

public partial class Enemy : Node3D
{
	public Vector3 velocity {get ; set; }

	public override void _PhysicsProcess(double delta)
	{
		Position += velocity * (float)delta;
	}

}
