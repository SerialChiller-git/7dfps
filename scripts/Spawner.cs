using Godot;
using System;

public partial class Spawner : Node3D
{
	[Export] public PackedScene Enemy {get ; set; }

	private int skullCount = 10;
	private Timer mobTimer;
	private float speed = 1f;

	private bool canSpawn = true;

	private Vector3 direction =  new Vector3(-6, 4, 0);
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		mobTimer = GetNode<Timer>("MobTimer");
		GetNode<Timer>("StartTimer").Start();
	}


	private void OnStartTimerTimeout()
	{
		if (canSpawn)
		{
			GetNode<Timer>("MobTimer").Start();
		}
	}

	private void OnMobTimerTimeout()
	{
		skullCount--;
		Enemy enemy = Enemy.Instantiate<Enemy>();

		var mobSpawnLocation = GetNode<PathFollow3D>("MobPath/MobSpawnLocation");
		mobSpawnLocation.ProgressRatio = GD.Randf();


		enemy.Position = mobSpawnLocation.Position;
		
		
		enemy.SetVelocity(direction*speed);

		AddChild(enemy);

		if(skullCount <= 0)
		{
			mobTimer.Stop();
			canSpawn = false;
		}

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
