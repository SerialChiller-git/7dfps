using Godot;
using System;

public partial class Enemy : Node3D
{

	[Export] public RigidBody3D enemyRigidBody {get; set ;}

	[Export] public AnimatedSprite3D enemyAnimation;

	private Node3D target;
	private float homingDelay;
	private float homingSpeed;
	private bool isDying;


	public override void _Ready()
	{
		
	}

	public void SetVelocity(Vector3 velocity, Node3D homingTarget)
	{
		enemyRigidBody.LinearVelocity = velocity;
		target = homingTarget;
		homingDelay = 1f + GD.Randf();
		homingSpeed = velocity.Length();
	}

	private void OnDeathAnimationFinish()
	{
		if (GetParent() is Spawner spawner)
		{
			spawner.OnEnemyKilled();
		}
		QueueFree();
	}

	public void gotShot()
	{
		if (isDying)
		{
			return;
		}

		isDying = true;
		enemyRigidBody.LinearVelocity = Vector3.Zero;
		enemyRigidBody.Freeze = true;
		enemyAnimation.Play("death_animation");
	}

	public override void _PhysicsProcess(double delta)
	{
		if (isDying || target == null)
		{
			return;
		}

		Vector3 toTarget = target.GlobalPosition - enemyRigidBody.GlobalPosition;
		if (target is Player player && toTarget.LengthSquared() <= 2.25f)
		{
			player.Die();
			return;
		}

		homingDelay -= (float)delta;
		if (homingDelay > 0f)
		{
			return;
		}

		if (toTarget.LengthSquared() > 0.001f)
		{
			enemyRigidBody.LinearVelocity = toTarget.Normalized() * homingSpeed;
		}
	}


}
