using UnityEngine;

public class BasicEnemy : Enemy
{
    protected override void Start()
    {
        base.Start(); // Initializes the base variables first
        
        // Makes it fast
        agent.speed = 5.0f; 
    }
}