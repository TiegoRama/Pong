using Godot;

public partial class GameSettings : Node
{
    // Paramètres globaux pour la difficulté du CPU
    public static float CpuSpeed = 0.7f;
    public static int CpuDeadZone = 15;
    public static string Difficulty = "MOYEN";

    // Pamètres pour gagner ou perdre
    public static int WinningScore = 3;
    public static int[] score = new int[] { 0, 0 };

    public static bool video = false;



    

    
    
}