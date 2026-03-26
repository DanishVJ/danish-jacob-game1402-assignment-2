using UnityEngine;
using System.Collections;

public class RedTarget : MonoBehaviour
{
    [SerializeField] private float shrinkSpeed = 5f;
    private bool _isDead = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (_isDead) return;
        
        if (collision.gameObject.CompareTag("Arrow"))
        {
            _isDead = true;
            GameManager.Instance.AddScore(10);
            
            Destroy(collision.gameObject);
            StartCoroutine(ShrinkAndDestroy());
        }
    }

    // To smoothly remove the target
    private IEnumerator ShrinkAndDestroy()
    {
        while (transform.localScale.x > 0.01f)
        {
            // Lerp the scale down to zero over time
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, Time.deltaTime * shrinkSpeed);
            yield return null; 
        }

        Destroy(gameObject);
    }
}