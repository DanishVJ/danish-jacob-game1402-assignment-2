using System.Collections;
using UnityEngine;

public class AdvancedEnemy : Enemy
{
    protected override void Start()
    {
        base.Start(); // Essential initialization
        maxHealth = 5;
        currentHealth = maxHealth;
    }

    protected override IEnumerator HitRoutine()
    {
        currentState = EnemyState.HIT;
        enemyAnimator.PlayHit();
        agent.isStopped = true;
        
        // Advanced enemy recovers faster and gets an "enrage" speed boost
        yield return new WaitForSeconds(0.2f); 
        
        agent.isStopped = false;
        agent.speed += 2.0f;
        currentState = EnemyState.CHASE;
    }
}