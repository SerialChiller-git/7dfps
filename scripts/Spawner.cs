using Godot;
using System;

public partial class Spawner : Node3D
{
	[Export] public PackedScene Enemy {get ; set; }
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		GetNode<Timer>("StartTimer").Start();
	}


	private void OnStartTimerTimeout()
	{
		GetNode<Timer>("MobTimer").Start();
	}

	private void OnMobTimerTimeout()
	{
		Enemy enemy = Enemy.Instantiate<Enemy>();

		var mobSpawnLocation = GetNode<PathFollow3D>("MobPath/MobSpawnLocation");
		mobSpawnLocation.ProgressRatio = GD.Randf();


		enemy.Position = mobSpawnLocation.Position;
		Vector3 direction = -mobSpawnLocation.GlobalBasis.Y;
		float speed = 10f;
		enemy.velocity = direction.Normalized() * speed;

		AddChild(enemy);
		GD.Print(enemy.Position);
	}

	public override void _PhysicsProcess(double delta)
	{
		
	}


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
