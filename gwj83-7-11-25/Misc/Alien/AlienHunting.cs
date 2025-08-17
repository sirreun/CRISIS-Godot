using Godot;
using System.Collections.Generic;

public partial class AlienHunting : Area2D
{
	[Export] public float Speed = 1000.0f;
	[Export] public float ViewportBuffer = 200.0f; // Extra space beyond viewport before despawning
	
	private Node2D _currentTarget;
	private bool _isHunting = false;
	private bool _movingRight = true;
	private bool _spawnFromRight = true; // CHANGED: Start right to left
	private AnimatedSprite2D _animatedSprite;
	private bool[] _humansDead = new bool[7]; // Track which humans are dead
	private Queue<int> _huntQueue = new Queue<int>(); // Queue for pending hunts
	private bool _hasKilledTarget = false; // Track if we've killed the target
	private int loopStart = 4;
	private int loopEnd = 8;
	
	public override void _Ready()
	{
		// Connect to collision detection
		AreaEntered += OnAreaEntered;
		
		// Get the AnimatedSprite2D
		_animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		
		

		// Connect all detection areas (7 areas total)
		for (int i = 0; i < 7; i++)
		{
			string areaName = i == 0 ? "detectPlayer" : $"detectPlayer{i + 1}";
			
			// Safety check before connecting
			if (HasNode($"../DetectionAreas/{areaName}"))
			{
				Area2D area = GetNode<Area2D>($"../DetectionAreas/{areaName}");
				
				int humanIndex = i; 
				area.BodyEntered += (body) => {
					
					if (body.Name == "_Roomba (Player)")
					{
						// Check if human is already dead
						if (_humansDead[humanIndex])
						{
							return;
						}
						
						if (!_isHunting)
						{
							
							StartHunt(humanIndex);
						}
						else
						{
							// Queue the hunt instead of rejecting it
							_huntQueue.Enqueue(humanIndex);
						}
					}
				};
			}
		}
		
		// Start invisible and inactive
		Visible = false;
	}
	
	public override void _PhysicsProcess(double delta)
	{
		if (!_isHunting) return;
		
		// If we still have a target, match their Y position
		if (_currentTarget != null)
		{
			GlobalPosition = new Vector2(GlobalPosition.X, _currentTarget.GlobalPosition.Y);
		}
		
		// Continue moving horizontally (whether we have a target or not)
		GlobalPosition += Vector2.Right * Speed * (_movingRight ? 1 : -1) * (float)delta;
		
		// CHANGED: Only check viewport bounds AFTER killing the target
		if (_hasKilledTarget && IsOutOfViewport())
		{
			EndHunt();
		}
	}
	
	private bool IsOutOfViewport()
	{
		// Get the camera and viewport bounds
		Viewport viewport = GetViewport();
		Camera2D camera = viewport.GetCamera2D();
		
		if (camera != null)
		{
			// Get camera's view rectangle
			Vector2 viewportSize = viewport.GetVisibleRect().Size;
			Vector2 cameraPos = camera.GlobalPosition;
			float zoom = camera.Zoom.X; // Assuming uniform zoom
			
			// Calculate actual visible bounds accounting for zoom
			float leftBound = cameraPos.X - (viewportSize.X / (2 * zoom)) - ViewportBuffer;
			float rightBound = cameraPos.X + (viewportSize.X / (2 * zoom)) + ViewportBuffer;
			
			// Check if alien is outside these bounds
			return GlobalPosition.X < leftBound || GlobalPosition.X > rightBound;
		}
		else
		{
			// Fallback to fixed bounds if no camera found
			return GlobalPosition.X > 3000 || GlobalPosition.X < -1000;
		}
	}
	
	private void StartHunt(int humanIndex)
	{
		// Get target human
		string humanName = humanIndex == 0 ? "Human" : $"Human{humanIndex + 1}";
		
		// Try path
		string humanPath = $"../NPCs/{humanName}";  
		if (HasNode(humanPath))
		{
			_currentTarget = GetNode<Node2D>(humanPath);
			GD.Print($"Found human at: {humanPath}");
		}
		else
		{
			GD.PrintErr($"Could not find human: {humanName} at path");
			return;
		}
		
		if (_currentTarget == null) return;
		
		// Set movement direction and spawn position
		_movingRight = !_spawnFromRight;
		
		// Get camera position for dynamic spawn positioning
		Viewport viewport = GetViewport();
		Camera2D camera = viewport.GetCamera2D();
		float spawnOffset = 800.0f; // Distance off-screen to spawn
		
		if (camera != null)
		{
			Vector2 viewportSize = viewport.GetVisibleRect().Size;
			Vector2 cameraPos = camera.GlobalPosition;
			float zoom = camera.Zoom.X;
			
			float leftEdge = cameraPos.X - (viewportSize.X / (2 * zoom)) - spawnOffset;
			float rightEdge = cameraPos.X + (viewportSize.X / (2 * zoom)) + spawnOffset;
			
			GlobalPosition = new Vector2(_spawnFromRight ? rightEdge : leftEdge, _currentTarget.GlobalPosition.Y);
		}
		else
		{
			// Fallback to fixed positions
			GlobalPosition = new Vector2(_spawnFromRight ? 2500 : -800, _currentTarget.GlobalPosition.Y);
		}
		
		// Start hunting
		_isHunting = true;
		_hasKilledTarget = false; // Reset kill flag for new hunt
		Visible = true;
		
		// ADDED: Start hunt animation and handle flipping
		if (_animatedSprite != null)
		{
			_animatedSprite.AnimationFinished += OnAnimationFinished;
			_animatedSprite.FrameChanged += OnFrameChanged;
			
			_animatedSprite.Play("hunt");
			_animatedSprite.FlipH = _movingRight; // Flip when moving right
		}
		
		// Alternate spawn side for next time
		_spawnFromRight = !_spawnFromRight;
	
	}
	
	private void OnFrameChanged()
	{
		if (_animatedSprite.Frame == loopEnd)
		{
			_animatedSprite.Frame = loopStart;
		}
	}
	private void OnAnimationFinished()
	{
		_animatedSprite.Frame = loopStart;
		_animatedSprite.Play("hunt");
	}
	
	private void EndHunt()
	{
		GD.Print($"🏁 HUNT ENDED - Alien going invisible");
		_isHunting = false;
		_hasKilledTarget = false; // Reset kill flag
		Visible = false;
		
		// Stop animation
		if (_animatedSprite != null)
		{
			_animatedSprite.Stop();
		}
		
		_currentTarget = null;
		
		// ADDED: Process queued hunts
		ProcessHuntQueue();
	}

	private void ProcessHuntQueue()
	{
		if (_huntQueue.Count > 0)
		{
			int nextHumanIndex = _huntQueue.Dequeue();

			// Check if the queued human is still alive
			if (!_humansDead[nextHumanIndex])
			{
				StartHunt(nextHumanIndex);
			}
		}
	}
	
	private void OnAreaEntered(Area2D area)
	{
		GD.Print($"player entered {area.Name} (Parent: {area.GetParent().Name})");

		// Check if we hit our current target
		if (_isHunting && _currentTarget != null && area.GetParent() == _currentTarget)
		{
			AnimatedSprite2D humanSprite = _currentTarget.GetNode<AnimatedSprite2D>(">AnimatedSprite2D");
			if (humanSprite != null)
			{
				humanSprite.Call("Kill");
			}

			// Mark this human as dead
			string targetName = _currentTarget.Name;
			if (targetName == "Human")
			{
				_humansDead[0] = true;
			}
			else if (targetName.StartsWith("Human"))
			{
				string numberPart = targetName.Substring(5); // Remove "Human" prefix
				if (int.TryParse(numberPart, out int humanNumber) && humanNumber >= 2 && humanNumber <= 7)
				{
					_humansDead[humanNumber - 1] = true; // Convert to 0-based index
				}
			}

			GD.Print($"hunting:{targetName}");
			// Mark that we've killed the target, continue flying until out of viewport
			_hasKilledTarget = true;
			_currentTarget = null; // Clear target to prevent multiple kills
		}
	}
}
