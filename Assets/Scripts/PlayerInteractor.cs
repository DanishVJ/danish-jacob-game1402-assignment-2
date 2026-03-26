using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private InputAction interactionInput;

    private IInteractable _interactable;
    private IInteractable _tempInteractable;

    void OnEnable()
    {
        interactionInput.Enable();
        interactionInput.performed += Interact;
    }   

    void OnDisable()
    {
        interactionInput.performed -= Interact;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the object we entered has the interactable interface
        _tempInteractable = other.GetComponent<IInteractable>();

        if(_tempInteractable != null)
        {
            _interactable = _tempInteractable;
            _interactable?.OnHoverIn(); // Show UI prompt
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var interactable = other.GetComponent<IInteractable>();

        // If we leave the specific object we were looking at, hide prompt
        if (interactable != null && interactable == _interactable)
        {
            _interactable.OnHoverOff();
            _interactable = null;
        }
    }

    private void Interact(InputAction.CallbackContext context)
    {
        // Fire the interaction logic on the target object
        _interactable?.OnInteract();
    }
}