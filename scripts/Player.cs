using Godot;
using System;
using System.Net.Http;

public partial class Player : CharacterBody3D
{

	
	[Export] public float mouseSens = 0.002f;
	[Export] public float range = 100f;
	[Export] public RayCast3D raycast;

	[Export] public AnimatedSprite2D gunAnimation;

	[Export] public Label cash;

	[Export] public AudioStreamPlayer walkAudio;
	[Export] public AudioStreamPlayer gunAudio;
	
	[Export] public AudioStreamPlayer deathAudioPlayer;
	private static int money = 0;
	public const float Speed = 5.0f;
	
	private Node3D _head;
	private float _pitch;
	private bool _isDead;
	
	private bool isShooting = false;
	private bool isReloading = false;

	private float reloadTime = 0.5f;

	private void OnAnimationFinish()
	{
		isShooting = false;
		gunAnimation.Play("default");
	}
	private void shoot()
	{	
		
		if(!isShooting ){
			raycast.ForceRaycastUpdate();

			GodotObject collider = raycast.GetCollider();

			GD.Print($"Hit {collider}");

			if (collider is Node colliderNode && colliderNode.GetParent() is Enemy enemy)
			{
				enemy.gotShot();
			}
			isShooting = true;
			gunAnimation.Play("shoot_animation");
			gunAudio.Play();
		}
		
		
	}

	public void Die()
	{
		if (_isDead)
		{
			return;
		}
		_isDead = true;
		money = Math.Max(0, money - 20);
		interaction_logic.isPlaying = false;
		deathAudioPlayer.Finished += OnDeathAudioFinished;
		deathAudioPlayer.Play();
	}

	private void OnDeathAudioFinished()
	{
		GetTree().CallDeferred("reload_current_scene");
	}

	public void AwardRoundReward()
	{
		money += 10;
		cash.Text = $"${money}k / 100k";

		if (money >= 100)
		{
			interaction_logic.isPlaying = false;
			Error error = GetTree().ChangeSceneToFile("res://scenes/victory.tscn");
			if (error != Error.Ok)
			{
				GD.PushError($"Could not open victory scene: {error}");
			}
		}
	}


	public override void _Ready()
	{
		_head = GetNode<Node3D>("Head");
		raycast.TargetPosition = new Vector3(0f, 0f, -range);
		raycast.Enabled = true;
		Input.MouseMode = Input.MouseModeEnum.Captured;
		cash.Text = $"${money} / 100k";
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (_isDead)
		{
			return;
		}

		if(@event is InputEventMouseMotion motion && 
			Input.MouseMode == Input.MouseModeEnum.Captured &&
			_head != null
		)
		{
			RotateY(-motion.Relative.X * mouseSens);

			_pitch -= motion.Relative.Y * mouseSens;
			_pitch = Mathf.Clamp(_pitch, Mathf.DegToRad(-90f), Mathf.DegToRad(90f));

			Vector3 headRotation = _head.Rotation;
			headRotation.X = _pitch;
			_head.Rotation = headRotation;
		}

		if (@event.IsActionPressed("shoot"))
		{
			shoot();
			GetViewport().SetInputAsHandled();
		}
	}


	public override void _PhysicsProcess(double delta)
	{	
		if (_isDead)
		{
			return;
		}

		Vector3 velocity = Velocity;

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
			if (!walkAudio.Playing)
			{
				walkAudio.Play();
			}
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
			walkAudio.Stop();
		}

		Velocity = velocity;
		MoveAndSlide();
	}


}
