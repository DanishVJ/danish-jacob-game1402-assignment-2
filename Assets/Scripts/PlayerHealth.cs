using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float flickerDuration = 0.1f;
    [SerializeField] private float invulnerabilityTime = 1.5f;
    
    // Array of renderers so we can flicker all body parts of the character model
    [SerializeField] private Renderer[] playerRenderers; 

    private int _currentHealth;
    private bool _isInvulnerable = false;

    void Start()
    {
        _currentHealth = maxHealth;
        UIManager.Instance.UpdateHealthDisplay(_currentHealth);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Check if we hit an enemy/hazard tagged as ShootTarget
        if (collision.gameObject.CompareTag("ShootTarget") && !_isInvulnerable)
        {
            TakeDamage(1);
        }
    }

    public void TakeDamage(int amount)
    {
        _currentHealth -= amount;
        UIManager.Instance.UpdateHealthDisplay(_currentHealth);

        if (_currentHealth <= 0)
        {
            GameManager.Instance.RestartGame();
        }
        else
        {
            StartCoroutine(DamageFlicker());
        }
    }

    private IEnumerator DamageFlicker()
    {
        _isInvulnerable = true;
        float timer = 0;

        // Toggle mesh renderers on and off to create the flashing effect
        while (timer < invulnerabilityTime)
        {
            foreach (Renderer ren in playerRenderers)
            {
                if (ren != null) ren.enabled = !ren.enabled;
            }
            
            yield return new WaitForSeconds(flickerDuration);
            timer += flickerDuration;
        }

        // Safety: Ensure all parts are back to visible after flickering
        foreach (Renderer ren in playerRenderers)
        {
            if (ren != null) ren.enabled = true;
        }
        
        _isInvulnerable = false;
    }
}