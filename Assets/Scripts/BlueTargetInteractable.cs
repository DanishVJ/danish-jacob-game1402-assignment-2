using UnityEngine;
using System.Collections;

public class BlueTargetInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private float shrinkSpeed = 8f;
    
    private bool _collected;
    private Transform _targetToShrink;

    private void Start()
    {
        _targetToShrink = transform.parent != null ? transform.parent : transform;
    }

    public void OnHoverIn()
    {
        if (_collected) return;
        Toast.Instance.ShowToast("Press E to Collect");
    }

    public void OnHoverOff()
    {
        if (_collected) return;
        Toast.Instance.HideToast();
    }

    public void OnInteract()
    {
        if (_collected) return;

        _collected = true;
        Toast.Instance.HideToast();
        
        StartCoroutine(ShrinkAndDestroy());
    }

    private IEnumerator ShrinkAndDestroy()
    {
        while (_targetToShrink.localScale.x > 0.01f)
        {
            _targetToShrink.localScale = Vector3.Lerp(_targetToShrink.localScale, Vector3.zero, Time.deltaTime * shrinkSpeed);
            yield return null; 
        }

        Destroy(_targetToShrink.gameObject);
    }
}