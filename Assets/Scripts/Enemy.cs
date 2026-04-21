using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] protected NavMeshAgent agent;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float chaseDistance = 10f;
    [SerializeField] private float giveUpDistance = 12f;
    [SerializeField] private float chaseCheckAngle = 45f;
    [SerializeField] protected EnemyAnimator enemyAnimator; // Updated reference
    [SerializeField] private DamageSource damageSource;
    [SerializeField] protected int maxHealth = 3;
    [SerializeField] private GameObject deathParticles;
    
    // Attack Variables
    [SerializeField] private float attackDistance = 1.5f; // Distance to trigger attack
    
    private Vector3 _directionToPlayer;
    
    protected EnemyState currentState;
    private Transform _currentTarget;
    private bool _isWaiting = false;
    protected int currentHealth;
    
    protected virtual void Start()
    {
        currentState = EnemyState.IDLE;
        damageSource.enabled = false; // Enemy is harmless by default
        currentHealth = maxHealth;
    }
    
    void FixedUpdate()
    {
        // If the enemy is dead or hit, stop all AI logic
        if (currentState == EnemyState.DIE || currentState == EnemyState.HIT) return;

        // IDLE STATE
        if (currentState == EnemyState.IDLE)
        {
            enemyAnimator.SetIdle(true);
            
            if (!_isWaiting)
            {
                StartCoroutine(WaitAndChooseARandomPointAndMove(5));
            }
            
            // Check for the player to chase
            if (IsPlayerInRange() && IsInFOV())
            {
                currentState = EnemyState.CHASE;
                enemyAnimator.SetIdle(false); // Clean exit from Idle
            }
        }
        // PATROL STATE
        else if (currentState == EnemyState.PATROL)
        {
            enemyAnimator.SetWalk(true);
            
            if (agent.remainingDistance <= .2f)
            {
                currentState = EnemyState.IDLE;
                enemyAnimator.SetWalk(false); // Clean exit from Walk
            }
            
            // Check for the player to chase
            if (IsPlayerInRange() && IsInFOV())
            {
                currentState = EnemyState.CHASE;
                enemyAnimator.SetWalk(false); // Clean exit from Walk
            }
        }
        // CHASE STATE
        else if (currentState == EnemyState.CHASE)
        {
            enemyAnimator.SetChase(true);
            agent.SetDestination(playerTransform.position);
            
            // Transition to Attack state if close enough
            if (Vector3.Distance(transform.position, playerTransform.position) <= attackDistance)
            {
                currentState = EnemyState.ATTACK;
                damageSource.enabled = true;
                enemyAnimator.SetChase(false); // Clean exit from Chase
                enemyAnimator.SetAttack(true); // Trigger attack animation on
            }
            
            // Give up
            if (HasPlayerGoneAwayFromMeTooSad())
            {
                currentState = EnemyState.IDLE;
                enemyAnimator.SetChase(false); // Clean exit from Chase
            }
        }
        // ATTACK STATE
        else if (currentState == EnemyState.ATTACK)
        {
            CheckAttackDistance();
        }
    }

    // Checks if we should return to chase or stay attacking
    private void CheckAttackDistance()
    {
        // Return to chase if player moves out of attack range
        if (Vector3.Distance(transform.position, playerTransform.position) > attackDistance)
        {
            currentState = EnemyState.CHASE;
            enemyAnimator.SetAttack(false);   // Stop attack animation
            damageSource.enabled = false;     // Turns damage OFF when chasing
        }
    }

    private IEnumerator WaitAndChooseARandomPointAndMove(float timeToWait)
    {
        _isWaiting = true;
        yield return new WaitForSeconds(timeToWait);
        currentState = EnemyState.PATROL;
        enemyAnimator.SetIdle(false); // Clean exit from Idle
        ChooseARandomPointAndMove();
        _isWaiting = false;
    }

    private void ChooseARandomPointAndMove()
    {
        if (patrolPoints.Length <= 0) return;
        _currentTarget = patrolPoints[Random.Range(0, patrolPoints.Length)];

        agent.SetDestination(_currentTarget.position);
    }

    private bool IsPlayerInRange()
    {
        return Vector3.Distance(transform.position, playerTransform.position) <= chaseDistance;
    }

    private bool HasPlayerGoneAwayFromMeTooSad()
    {
        return Vector3.Distance(transform.position, playerTransform.position) >= giveUpDistance;
    }

    private bool IsInFOV()
    {
        _directionToPlayer = (playerTransform.position - transform.position).normalized;
        return Vector3.Angle(transform.forward, _directionToPlayer) <= chaseCheckAngle;
    }
    
    public void TakeDamage(int damage)
    {
        if (currentState == EnemyState.DIE) return;

        currentHealth -= damage;
    
        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(HitRoutine());
        }
    }

    private void Die()
    {
        currentState = EnemyState.DIE;
        damageSource.enabled = false;
        agent.isStopped = true;
        
        if (deathParticles != null)
        {
            Instantiate(deathParticles, transform.position, Quaternion.identity);
        }
        
        // Ensure all animation states are reset on death
        enemyAnimator.SetIdle(false);
        enemyAnimator.SetWalk(false);
        enemyAnimator.SetChase(false);
        enemyAnimator.SetAttack(false);
        
        enemyAnimator.PlayDie();
        Destroy(gameObject, 3f);
    }

    protected virtual IEnumerator HitRoutine()
    {
        currentState = EnemyState.HIT;
        
        // Clear active animation states before playing hit
        enemyAnimator.SetIdle(false);
        enemyAnimator.SetWalk(false);
        enemyAnimator.SetChase(false);
        enemyAnimator.SetAttack(false);
        
        enemyAnimator.PlayHit();
        agent.isStopped = true;
        
        yield return new WaitForSeconds(0.5f);
        
        agent.isStopped = false;
        currentState = EnemyState.CHASE;
    }
}