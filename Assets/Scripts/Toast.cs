using TMPro;
using UnityEngine;

public class Toast : Singleton<Toast>
{
    [SerializeField] private GameObject toastUI;
    [SerializeField] private TMP_Text toastText;
    
    private void OnEnable()
    {
        GameEvents.OnPlayerDeath += ShowDeathMessage;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerDeath -= ShowDeathMessage;
    }

    private void ShowDeathMessage()
    {
        ShowToast("GAME OVER! YOU DIED!");
    }
    // ------------------------

    void Start()
    {
        toastUI.SetActive(false);
    }

    public void ShowToast(string textValue)
    {
        toastUI.SetActive(true);
        toastText.SetText(textValue);
    }

    public void HideToast()
    {
        toastUI.SetActive(false);
    }
}