using UnityEngine;
using Unity.Cinemachine;

public class CameraSwitcher : MonoBehaviour
{
    [SerializeField] private CinemachineCamera exploreCamera;
    [SerializeField] private CinemachineCamera aimCamera;
    [SerializeField] private PlayerController playerController;
    
    void OnEnable()
    {
        playerController.OnStateUpdated += SwitchCamera;
    }

    void OnDisable()
    {
        playerController.OnStateUpdated -= SwitchCamera;
    }

    private void SwitchCamera(PlayerState state)
    {
        switch (state)
        {
            case PlayerState.EXPLORE:
                exploreCamera.Prioritize();
                break;
            case PlayerState.AIM:
                aimCamera.Prioritize();
                break;
        }
    }
}
