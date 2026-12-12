using Godot;
using System;

public partial class Enemy : Node3D
{

	[Export] public RigidBody3D enemyRigidBody {get; set ;}
	public override void _Ready()
	{
		
	}

	public void SetVelocity(Vector3 velocity)
	{
		enemyRigidBody.LinearVelocity = velocity;
	}


}
