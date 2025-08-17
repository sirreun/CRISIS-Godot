using Godot;
using System;

public partial class PlayerControls : Area2D
{
    [Export]
    public int MovementSpeed = 400;

    [Export]
    private float RotationSpeed = 1.5f;
    private float _rotationDirection;

    [Export]
    private AnimatedSprite2D _animatedSprite2D;
    [Export]
    private float animationTurnOffset = 0.3f;
    private string[] animationNames = { "south", "southeast", "east", "northeast", "north", "northwest", "west", "southwest" };

    private Direction _direction; // used to determine what animation is used
    private Vector2 previousVelocity = Vector2.Zero;

    public Vector2 ScreenSize;

    private enum Direction
    {
        South = 0,
        SouthEast = 1,
        East = 2,
        NorthEast = 3,
        North = 4,
        NorthWest = 5,
        West = 6,
        SouthWest = 7,
    }

    public override void _Ready()
    {
        ScreenSize = GetViewportRect().Size;
        _direction = Direction.South;
        _animatedSprite2D.Animation = "south";
    }

    public override void _PhysicsProcess(double delta)
    {
        ActiveRotationMovement(delta);
    }


    private void ActiveRotationMovement(double delta)
    {
        Vector2 velocity = Vector2.Zero;
        if (Input.IsActionPressed("turn_right"))
        {
            velocity.X += 1;
        }

        if (Input.IsActionPressed("turn_left"))
        {
            velocity.X -= 1;
        }

        if (Input.IsActionPressed("turn_forward"))
        {
            velocity.Y -= 1;
        }

        if (Input.IsActionPressed("turn_backward"))
        {
            velocity.Y += 1;
        }

        if (velocity.Length() > 0)
        {
            velocity = velocity.Normalized() * MovementSpeed;
            previousVelocity = velocity;
        }
        else
        {
            velocity = previousVelocity;
        }

        /// Updates player position and keeps it within the bounds of the screen
        //TODO: keep within bounds of the map....maybe  or just use collisions
        if (Input.IsActionPressed("move"))
        {
            Position += velocity * (float)delta;
            Position = new Vector2(
                x: Mathf.Clamp(Position.X, 0, ScreenSize.X),
                y: Mathf.Clamp(Position.Y, 0, ScreenSize.Y)
            );
        }

        UpdateAnimation(velocity.Normalized());
    }

    private void UpdateAnimation(Vector2 velocity)
    {
        //GD.Print(velocity);
        if (velocity.X > animationTurnOffset) // x = 1
        {
            if (velocity.Y > animationTurnOffset) // y = 1
            {
                _direction = Direction.SouthEast; // (1, 1)
            }
            else if (velocity.Y > animationTurnOffset * -1) // y = 0
            {
                _direction = Direction.East; // (1, 0)
            }
            else // y = -1
            {
                _direction = Direction.NorthEast; // (1, -1)
            }
        }
        else if (velocity.X > animationTurnOffset * -1) // x = 0
        {
            if (velocity.Y > animationTurnOffset) 
            {
                _direction = Direction.South; // (0, 1)
            }
            else if (velocity.Y > animationTurnOffset * -1)
            {
                _direction = Direction.NorthWest; // (0, 0)
            }
            else
            {
                _direction = Direction.North; // (0 , -1)
            }
        }
        else // x = -1
        {
            if (velocity.Y > animationTurnOffset)
            {
                _direction = Direction.SouthWest; // (-1, 1)
            }
            else
            {
                _direction = Direction.West; // (-1, 0)
            }
        }

        _animatedSprite2D.Animation = animationNames[(int)_direction];
    }
}
