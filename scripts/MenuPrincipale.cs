using Godot;

public partial class MenuPrincipale : Node2D
{
    // Plus besoin de stocker le CPU ici!
    private void _on_jouer_pressed()
    {
        // Changer vers la scène de jeu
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
}