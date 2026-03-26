using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private GameObject instructionPanel;
    [SerializeField] private float instructionDisplayTime = 5f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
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