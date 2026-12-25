using UnityEngine;

public class ModifierSelectionUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject backgroundPanel;
    [SerializeField] private ModifierChoiceUI choicePrefab;
    [SerializeField] private Transform choicesContainer;
    [SerializeField] private GameObject choicesPanel;

    [Header("References")]
    [SerializeField] private GameManager gameManager;

    private ModifierChoiceUI[] spawnedChoices = new ModifierChoiceUI[2];

    public void ShowChoices(ModifierChoice[] choices)
    {
        ClearChoices();

        backgroundPanel.SetActive(true);
        choicesPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        for (int i = 0; i < choices.Length; i++)
        {
            if (choices[i] == null)
                continue;

            spawnedChoices[i] = Instantiate(choicePrefab, choicesContainer);
            spawnedChoices[i].Setup(choices[i], i, SelectChoice);
        }
        Time.timeScale = 0;
    }

    public void HideChoices()
    {
        backgroundPanel.SetActive(false);
        choicesPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1;
    }

    private void SelectChoice(int index)
    {
        gameManager.SelectModifier(index);
        HideChoices();
    }

    private void ClearChoices()
    {
        foreach (ModifierChoiceUI choice in spawnedChoices)
        {
            if (choice != null)
                Destroy(choice.gameObject);
        }

        spawnedChoices = new ModifierChoiceUI[2];
    }
}