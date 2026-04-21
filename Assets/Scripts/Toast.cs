using TMPro;
using UnityEngine;

public class Toast : Singleton<Toast>
{
    [SerializeField] private GameObject toastUI;
    [SerializeField] private TMP_Text toastText;

    protected override void Awake()
    {
        base.Awake();
    }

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