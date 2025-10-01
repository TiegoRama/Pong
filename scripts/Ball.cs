using Godot;
using System;
using System.IO;

public partial class Ball : CharacterBody2D
{
    private Vector2 win_size;
    private const int START_SPEED = 500;
    const int ACCEL = 50;
    private int SPEED;

    private Vector2 dir;
    private AudioStreamPlayer hitsound;
    public override void _Ready()
    {
        win_size = GetViewportRect().Size;
        hitsound = GetNode<AudioStreamPlayer>("../pong");
        

    }
    public void New_Ball()
    {
        // Randomize start position and direction
        Vector2 pos = Position;
        pos.X = win_size.X / 2;
        pos.Y = (float)GD.RandRange(200, win_size.Y - 200);
        Position = pos;

        SPEED = START_SPEED;
        dir = RandomDirection();
    }
    public override void _PhysicsProcess(double delta)
    {
        var collision = MoveAndCollide(dir * SPEED * (float)delta);

        if (collision != null)
        {
            var collider = collision.GetCollider();

            // If ball hits paddle
            if (collider == GetNode("../Player") || collider == GetNode("../CPU"))
            {
                SPEED += ACCEL;
                dir = NewDirection((Node2D)collider);
                hitsound.Play();
            }
            // If it hits a wall
            else
            {
                dir = dir.Bounce(collision.GetNormal());
                hitsound.Play();
            }
        }
    }

    private Vector2 RandomDirection()
    {
        Vector2 newDir = new Vector2();

        newDir.X = (new int[] { 1, -1 })[GD.Randi() % 2];

        // Nombre aléatoire entre -1 et 1
        newDir.Y = (float)GD.RandRange(-1.0, 1.0);

        return newDir.Normalized();
    }
    private Vector2 NewDirection(Node2D paddle)
    {
        Vector2 newDir = new Vector2();

        // Direction X
        if (Position.X < win_size.X / 2)
        {
            newDir.X = 1;
        }
        else
        {
            newDir.X = -1;
        }

        // Direction Y
        float relativeY = paddle.Position.Y - Position.Y;
        float normRelativeY = relativeY / (paddle.GetNode<ColorRect>("ColorRect").Size.Y / 2);
        newDir.Y = -normRelativeY;

        return newDir.Normalized();
    }
}