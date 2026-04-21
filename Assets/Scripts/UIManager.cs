using UnityEngine;
using TMPro;

public class UIManager : Singleton<UIManager>
{
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private GameObject instructionPanel;
    [SerializeField] private float instructionDisplayTime = 5f;

    protected override void Awake()
    {
        base.Awake();
    }

    void Start()
    {
        // Automatically hide the instructions after the specified duration
        instructionPanel.SetActive(true);
        Invoke(nameof(HideInstructions), instructionDisplayTime);
    }

    public void UpdateHealthDisplay(int health)
    {
        healthText.text = "HP: " + health;
    }

    private void HideInstructions()
    {
        instructionPanel.SetActive(false);
    }
}