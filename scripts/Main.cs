using Godot;
using System;
using System.Threading;

public partial class Main : Sprite2D
{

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

    private  void _on_score_right_body_entered(Node2D body)
    {

        GetNode<Label>("Hud/PlayerScore").Text = (++GameSettings.score[0]).ToString();
        if (GameSettings.video == true)
        {
            Random random = new Random();
            int index = random.Next(goalVideos.Length);
            Videoplayer = GetNode<VideoStreamPlayer>("VideoStreamPlayer");
            Videoplayer.Stream = GD.Load<VideoStream>(goalVideos[index]);
            Videoplayer.Play();
                if (GameSettings.score[0] == 3)
        {
                    Videoplayer.Stream = GD.Load<VideoStream>("res://assets/Mbappe Tes pas content Triplé.ogv");
                    Videoplayer.Play();
        }
        }
        if (GameSettings.score[0] == GameSettings.WinningScore)
            winner();
        else
            resetposition();


    }
    private  void _on_score_left_body_entered(Node2D body)
    {
        GetNode<Label>("Hud/CPUScore").Text = (++GameSettings.score[1]).ToString();

        if (GameSettings.video == true)
        {
            Videoplayer = GetNode<VideoStreamPlayer>("VideoStreamPlayer");
            Videoplayer.Stream = GD.Load<VideoStream>(missVideos[new Random().Next(missVideos.Length)]);
            Videoplayer.Play();
        }
       

        if (GameSettings.score[1] == GameSettings.WinningScore)
            winner();
        else
            resetposition();
    }
    private async void winner()
    {
        if (GameSettings.score[0] == GameSettings.WinningScore)
        {
            GetNode<Label>("Hud/Label").Text = "🏆 Vous avez gagné ! 🏆";
            await ToSignal(GetTree().CreateTimer(5.5), Godot.Timer.SignalName.Timeout);
            GetTree().ChangeSceneToFile("res://scenes/menu_principale.tscn");


        }
        else if (GameSettings.score[1] == GameSettings.WinningScore)
        {
            GetNode<Label>("Hud/Label").Text = "💀 Vous avez perdu ! 💀";
            await ToSignal(GetTree().CreateTimer(5.5), Godot.Timer.SignalName.Timeout);
            GetTree().ChangeSceneToFile("res://scenes/menu_principale.tscn");

        }
    }
    private async void resetposition()
    {
        GetNode<StaticBody2D>("Player").Position = new Vector2(50, 324);
        GetNode<StaticBody2D>("CPU").Position = new Vector2(1082, 324);
        await ToSignal(GetTree().CreateTimer(2.0), Godot.Timer.SignalName.Timeout);
        GetNode<Ball>("Ball").New_Ball();
    }
   
}

