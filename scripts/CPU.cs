using Godot;
using System;

public partial class CPU : StaticBody2D
{
    [Export] public float CpuSpeedMultiplier = 0.7f;
    [Export] public int DeadZone = 10;
    
    private Vector2 ballPos;
    private int dis;
    private int winHeight;
    private int pHeight;
    
    public override void _Ready()
    {
        // 🌟 APPLIQUER LES PARAMÈTRES DU MENU
        CpuSpeedMultiplier = GameSettings.CpuSpeed;
        DeadZone = GameSettings.CpuDeadZone;
        
        GD.Print($"🤖 CPU initialisé - Difficulté : {GameSettings.Difficulty}");
        GD.Print($"   Vitesse : {CpuSpeedMultiplier}x, DeadZone : {DeadZone}px");
        
        winHeight = (int)GetViewportRect().Size.Y;
        pHeight = (int)GetNode<ColorRect>("ColorRect").Size.Y;
    }
    
    public override void _Process(double delta)
    {
        ballPos = GetNode<CharacterBody2D>("../Ball").Position;
        dis = (int)(ballPos.Y - Position.Y);
        
        if (Mathf.Abs(dis) > DeadZone)
        {
            Vector2 pos = Position;
            
            if (dis < 0)
            {
                pos.Y -= Main.PADDLE_SPEED * CpuSpeedMultiplier * (float)delta;
            }
            else if (dis > 0)
            {
                pos.Y += Main.PADDLE_SPEED * CpuSpeedMultiplier * (float)delta;
            }
            
            pos.Y = Mathf.Clamp(pos.Y, pHeight / 2, winHeight - pHeight / 2);
            Position = pos;
        }
    }
}