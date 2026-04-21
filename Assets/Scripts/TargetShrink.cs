using UnityEngine;
using System.Collections;

public abstract class TargetShrink : MonoBehaviour
{
    // Shared coroutine: Both targets use this logic
    protected IEnumerator ShrinkAndDestroy(Transform target, float speed)
    {
        while (target.localScale.x > 0.01f)
        {
            // Lerp the scale down to zero over time
            target.localScale = Vector3.Lerp(target.localScale, Vector3.zero, Time.deltaTime * speed);
            yield return null; 
        }

        Destroy(target.gameObject);
    }
}