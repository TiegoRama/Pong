using Godot;
using System;
using System.Reflection.Metadata.Ecma335;

public partial class Player : StaticBody2D
{
    private int win_height;
    private int p_height;
    public override void _Ready()
    {
        win_height = (int)GetViewportRect().Size.Y;
        p_height = (int)GetNode<ColorRect>("ColorRect").Size.Y;
    }
    public override void _Process(double delta)
    {
        if (Input.IsActionPressed("haut"))
        {
            Position = new Vector2(Position.X, Position.Y - Main.PADDLE_SPEED * (float)delta);
        }
        else if (Input.IsActionPressed("bas"))
        {
            Position = new Vector2(Position.X, Position.Y + Main.PADDLE_SPEED * (float)delta);
        }
        Vector2 pos = Position;
        pos.Y = Mathf.Clamp(pos.Y, p_height / 2, win_height - p_height / 2);
        Position = pos;

    }
    
}