using Godot;
using System;
using System.Threading;

public partial class Main : Sprite2D
{
    private int[] score = new int[] { 0, 0 };
    public const int PADDLE_SPEED = 500;
    private VideoStreamPlayer Videoplayer;
    private string[] goalVideos = {
        "res://assets/des gestes jamais vu de ta vie.ogv",
        "res://assets/no_footwork.ogv"
    };
    private string[] missVideos = {
       "res://assets/no_footwork.ogv",
    
    };

    private void _on_ball_timer_timeout()
    {
        GetNode<Ball>("Ball").New_Ball();
    }
    public override void _Ready()
    {
         Random random = new Random();
            int index = random.Next(goalVideos.Length);
            GD.Print(index);
    }

    private async void _on_score_right_body_entered(Node2D body)
    {
        GetNode<Label>("Hud/PlayerScore").Text = (++score[0]).ToString();

        Random random = new Random();
        int index = random.Next(goalVideos.Length);
        Videoplayer = GetNode<VideoStreamPlayer>("VideoStreamPlayer");
        Videoplayer.Stream = GD.Load<VideoStream>(goalVideos[index]);
        Videoplayer.Play();

        if (score[0] == 3)
        {
            Videoplayer.Stream = GD.Load<VideoStream>("res://assets/Mbappe Tes pas content Triplé.ogv");
            Videoplayer.Play();
        }
            await ToSignal(GetTree().CreateTimer(0.5), Godot.Timer.SignalName.Timeout);
        GetNode<StaticBody2D>("Player").Position = new Vector2(50, 324);
        GetNode<StaticBody2D>("CPU").Position = new Vector2(1082, 324);
        await ToSignal(GetTree().CreateTimer(1.0), Godot.Timer.SignalName.Timeout);
        GetNode<Ball>("Ball").New_Ball();


    }
     private async void _on_score_left_body_entered(Node2D body)
    {
        GetNode<Label>("Hud/CPUScore").Text = (++score[1]).ToString();
        Videoplayer = GetNode<VideoStreamPlayer>("VideoStreamPlayer");
        Videoplayer.Stream = GD.Load<VideoStream>(missVideos[new Random().Next(missVideos.Length)]);
        Videoplayer.Play();
        await ToSignal(GetTree().CreateTimer(0.5), Godot.Timer.SignalName.Timeout);
        GetNode<StaticBody2D>("Player").Position = new Vector2(50, 324);
        GetNode<StaticBody2D>("CPU").Position = new Vector2(1082, 324);
        await ToSignal(GetTree().CreateTimer(1.0), Godot.Timer.SignalName.Timeout);

        GetNode<Ball>("Ball").New_Ball();
    }
}