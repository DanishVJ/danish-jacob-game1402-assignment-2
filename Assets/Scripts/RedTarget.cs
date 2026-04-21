using UnityEngine;
using System.Collections;

public class RedTarget : TargetShrink
{
    [SerializeField] private float shrinkSpeed = 5f;
    private bool _isDead = false;

    // This creates the shortcut you want without needing a Start() method
    private Transform _targetToShrink => transform;

    private void OnCollisionEnter(Collision collision)
    {
        if (_isDead) return;
        
        if (collision.gameObject.CompareTag("Arrow"))
        {
            _isDead = true;
            GameManager.Instance.AddScore(10);
            
            Destroy(collision.gameObject);
            
            StartCoroutine(ShrinkAndDestroy(_targetToShrink, shrinkSpeed));
        }
    }
}