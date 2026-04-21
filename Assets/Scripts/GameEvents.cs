using System;

public static class GameEvents
{
    public static Action OnPlayerDeath;
    
    public static Action<int> OnScoreChanged; 
}