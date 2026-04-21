using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // This will be called by "Start" button
    public void StartGame()
    {
        // IMPORTANT: Make sure this name matches your scene name EXACTLY 
        // (case-sensitive)
        SceneManager.LoadScene("SampleScene"); 
    }
}