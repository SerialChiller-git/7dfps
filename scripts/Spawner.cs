using Godot;
using System;

public partial class Spawner : Node3D
{
	[Export] public PackedScene Enemy {get ; set; }
	private const int startSkullCount = 10;
	private int skullCount = startSkullCount;
	private int activeSkullCount;
	private Timer mobTimer;
	private float speed = 1.2f;
	private Player player;


	private Vector3 direction =  new Vector3(-6, 4, 0);
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		mobTimer = GetNode<Timer>("MobTimer");
		player = GetParent().GetNode<Player>("Player/CharacterBody3D");
	}


	private void OnStartTimerTimeout()
	{
		if (interaction_logic.isPlaying)
		{
			GetNode<Timer>("MobTimer").Start();
		}
	}

	private void OnMobTimerTimeout()
	{
		if (skullCount <= 0)
		{
			mobTimer.Stop();
			return;
		}

		skullCount--;
		activeSkullCount++;
		Enemy enemy = Enemy.Instantiate<Enemy>();

		var mobSpawnLocation = GetNode<PathFollow3D>("MobPath/MobSpawnLocation");
		mobSpawnLocation.ProgressRatio = GD.Randf();


		enemy.Position = mobSpawnLocation.Position;
		
		
		var randomizedDirection = new Vector3(
			direction.X,
			direction.Y + 0.4f * (GD.Randf() * 2f - 1f),
			7f * (GD.Randf() * 2f - 1f)
		);
		float randomizedSpeed = speed * (0.9f + GD.Randf() * 0.2f);
		enemy.SetVelocity(randomizedDirection * randomizedSpeed, player);

		AddChild(enemy);

		if(skullCount <= 0)
		{
			mobTimer.Stop();
		}

		//GD.Print(enemy.Position);
	}

	public void OnEnemyKilled()
	{
		activeSkullCount--;
		if (skullCount == 0 && activeSkullCount == 0)
		{
			mobTimer.Stop();
			player.AwardRoundReward();
			interaction_logic.isPlaying = false;
			skullCount = startSkullCount;
			hasStarted = false;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		
	}

	private bool hasStarted;

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (!hasStarted && interaction_logic.isPlaying)
		{
			mobTimer.Start();
			hasStarted = true;
		}
	}
}
