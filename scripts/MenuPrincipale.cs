using Godot;

public partial class MenuPrincipale : Node2D
{
    private void _on_jouer_pressed()
    {
        GameSettings.score[0] = 0;
        GameSettings.score[1] = 0;
        GetTree().ChangeSceneToFile("res://scenes/main.tscn");


    }
    private void _on_facile_pressed()
    {
        // Sauvegarder les paramètres
        GameSettings.CpuSpeed = 0.5f;
        GameSettings.CpuDeadZone = 30;
        GameSettings.Difficulty = "FACILE";

        GD.Print("🟢 Difficulté : FACILE");


    }

    private void _on_moyen_pressed()
    {
        GameSettings.CpuSpeed = 0.7f;
        GameSettings.CpuDeadZone = 15;
        GameSettings.Difficulty = "MOYEN";

        GD.Print("🟡 Difficulté : MOYEN");
    }

    private void _on_difficile_pressed()
    {
        GameSettings.CpuSpeed = 1.2f;
        GameSettings.CpuDeadZone = 5;
        GameSettings.Difficulty = "DIFFICILE";

        GD.Print("🔴 Difficulté : DIFFICILE");
    }

    private void _on_plus_pressed()
    {
        GameSettings.WinningScore++;
        GetNode<Label>("Score").Text = GameSettings.WinningScore.ToString();
    }
    private void _on_moins_pressed()
    {
        if (GameSettings.WinningScore > 1)
        {
            GameSettings.WinningScore--;
            GetNode<Label>("Score").Text = GameSettings.WinningScore.ToString();
        }
    }


    private void _on_check_button_pressed()
    {
       GameSettings.video = !GameSettings.video;
       GD.Print("Video: " + GameSettings.video);
       
    }

}