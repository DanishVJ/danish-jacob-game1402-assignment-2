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
            Destroy(collision.gameObject);
            StartCoroutine(ShrinkAndDestroy());
        }
    }

    private IEnumerator ShrinkAndDestroy()
    {
        while (transform.localScale.x > 0.01f)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, Time.deltaTime * shrinkSpeed);
            yield return null; 
        }

        Destroy(gameObject);
    }
}