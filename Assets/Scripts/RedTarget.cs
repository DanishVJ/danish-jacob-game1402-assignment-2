using UnityEngine;
using System.Collections;

public class RedTarget : TargetShrink
{
    [SerializeField] private float shrinkSpeed = 5f;
    [SerializeField] private AudioClip hitSound;
    
    private bool _isDead = false;
    
    private Transform _targetToShrink => transform;

    private void OnCollisionEnter(Collision collision)
    {
        if (_isDead) return;
        
        if (collision.gameObject.CompareTag("Arrow"))
        {
            _isDead = true;
            GameManager.Instance.AddScore(10);
            
            if (hitSound != null)
            {
                AudioSource.PlayClipAtPoint(hitSound, transform.position);
            }
            
            Destroy(collision.gameObject);
            
            StartCoroutine(ShrinkAndDestroy(_targetToShrink, shrinkSpeed));
        }
    }
}