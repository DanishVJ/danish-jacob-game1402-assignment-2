using UnityEngine;

public class MouseBehaviour : MonoBehaviour
{
    void Start()
    {
        // Lock and hide the mouse for gameplay
        ShowMouse(false);
    }
    
    void Update()
    {
        // Monitor the GameManager; if the game stops, return control of the mouse to the player
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive)
        {
            ShowMouse(true);
        }
    }

    public void ShowMouse(bool value)
    {
        Cursor.visible = value;
        Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;
    }
}