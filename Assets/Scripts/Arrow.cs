using UnityEngine;

public class Arrow : MonoBehaviour
{
    private Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        // Destroys missed arrows
        Invoke(nameof(DestroyAfter), 5f);
    }

    void FixedUpdate()
    {
        // Make the arrow rotate to face where it's flying for realism
        if (_rb.linearVelocity.sqrMagnitude > 0.1f)
        {
            _rb.rotation = Quaternion.LookRotation(_rb.linearVelocity);
        }
    }

    void DestroyAfter()
    {
        Destroy(gameObject);
    }
}