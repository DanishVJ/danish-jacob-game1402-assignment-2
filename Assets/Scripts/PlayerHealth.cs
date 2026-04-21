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
    private Color[] _originalColors;

    void Start()
    {
        _currentHealth = maxHealth;
        UIManager.Instance.UpdateHealthDisplay(_currentHealth);

        // Save the original colors of all mesh parts so we can restore them later
        _originalColors = new Color[playerRenderers.Length];
        for (int i = 0; i < playerRenderers.Length; i++)
        {
            if (playerRenderers[i] != null)
                _originalColors[i] = playerRenderers[i].material.color;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        // Filters out common "background" collisions
        if (collision.gameObject.name == "Player" || collision.gameObject.name == "Ground") 
            return;

        // Uses GetComponentInParent so it finds the script even if you hit a child object
        DamageSource source = collision.gameObject.GetComponentInParent<DamageSource>();

        // Checkc (source.enabled) to make sure the enemy is in "Attack Mode"
        if (source != null && source.enabled && !_isInvulnerable)
        {
            Debug.Log("DANGER! Found DamageSource on: " + collision.gameObject.name);
            TakeDamage(source.damageAmount);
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

        // Flash the material color to Red to create the damage effect
        while (timer < invulnerabilityTime)
        {
            foreach (Renderer ren in playerRenderers)
            {
                if (ren != null) ren.material.color = Color.red;
            }
            
            yield return new WaitForSeconds(flickerDuration);
            
            // Restore original color
            for (int i = 0; i < playerRenderers.Length; i++)
            {
                if (playerRenderers[i] != null) playerRenderers[i].material.color = _originalColors[i];
            }

            yield return new WaitForSeconds(flickerDuration);
            timer += (flickerDuration * 2);
        }

        // Safety: Ensure all parts are back to their original color
        for (int i = 0; i < playerRenderers.Length; i++)
        {
            if (playerRenderers[i] != null) playerRenderers[i].material.color = _originalColors[i];
        }
        
        _isInvulnerable = false;
    }
}