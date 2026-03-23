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
        if (crossHairCanvas != null)
            crossHairCanvas.enabled = false;
    }

    private void StateUpdate(PlayerState newState)
    {
        _currentState = newState;

        if (crossHairCanvas != null)
        {
            crossHairCanvas.enabled = (_currentState == PlayerState.AIM);
        }
    }
}