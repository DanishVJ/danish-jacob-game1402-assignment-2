using System; // Required for Action
using UnityEngine;

public class PlayerMeleeCombat : MonoBehaviour
{
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private Vector3 attackBoxSize = new Vector3(1, 2, 1);
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private AudioClip punchSound;
    [SerializeField] private float volume = 1f;

    // Define the event
    public event Action OnAttackPerformed;

    public void PerformAttack()
    {
        // 1. Fire the event for the animator
        OnAttackPerformed?.Invoke();

        // 2. Perform the logic
        Vector3 boxCenter = transform.position + (transform.forward * attackRange);
        Collider[] hitEnemies = Physics.OverlapBox(boxCenter, attackBoxSize / 2, transform.rotation, enemyLayer);
        
        // Plays the sound if player actually hits something
        if (hitEnemies.Length > 0 && punchSound != null)
        {
            // Plays the sound at the center of the attack box
            // Uses a temporary AudioSource that destroys itself automatically
            AudioSource.PlayClipAtPoint(punchSound, boxCenter, volume);
        }

        foreach (Collider enemyCollider in hitEnemies)
        {
            Enemy enemy = enemyCollider.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(1);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + (transform.forward * attackRange), attackBoxSize);
    }
}