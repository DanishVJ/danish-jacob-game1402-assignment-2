using UnityEngine;
using System.Collections;

public class BlueTargetInteractable : TargetShrink, IInteractable
{
    [SerializeField] private float shrinkSpeed = 8f;
    
    private bool _collected;
    private Transform _targetToShrink;

    private void Start()
    {
        // If this script is on a child object, shrink the parent instead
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
        GameManager.Instance.AddScore(10);
        
        StartCoroutine(ShrinkAndDestroy(_targetToShrink, shrinkSpeed));
    }
}