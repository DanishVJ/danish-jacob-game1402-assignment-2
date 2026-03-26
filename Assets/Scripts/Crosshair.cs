using UnityEngine;

public class Crosshair : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Canvas crossHairCanvas;

    private PlayerState _currentState;

    void OnEnable()
    {
        if (player != null)
            player.OnStateUpdated += StateUpdate;
    }

    void OnDisable()
    {
        if (player != null)
            player.OnStateUpdated -= StateUpdate;
    }

    void Start()
    {
        // Start hidden
        if (crossHairCanvas != null)
            crossHairCanvas.enabled = false;
    }

    private void StateUpdate(PlayerState newState)
    {
        _currentState = newState;

        // Only enable the UI crosshair when the player is in AIM mode
        if (crossHairCanvas != null)
        {
            crossHairCanvas.enabled = (_currentState == PlayerState.AIM);
        }
    }
}