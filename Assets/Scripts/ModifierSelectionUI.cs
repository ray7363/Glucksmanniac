using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.UI;

public class ModifierSelectionUI : MonoBehaviour
{
    public static ModifierSelectionUI instance;
    
    [Header("UI References")]
    [SerializeField] private GameObject backgroundPanel;
    [SerializeField] private ModifierChoiceUI choicePrefab;
    [SerializeField] private Transform choicesContainer;
    [SerializeField] private Button rerollButton;
    [SerializeField] private TMP_Text rerollButtonText;
    [SerializeField] private GameObject choicesPanel;
    
    [Header("Current modifier overview")]
    [SerializeField] private GameObject textPrefab;
    [SerializeField] private GameObject backGroundPanelTwo;
    [SerializeField] private GameObject modifierOverview;
    [SerializeField] private Transform textContainer;
    
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    public static event Action onChoiceSelected;

    private ModifierChoiceUI[] spawnedChoices = new ModifierChoiceUI[2];
    private List<GameObject> spawnedOverviewTexts = new List<GameObject>();
    
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        
        if (rerollButton != null) rerollButton.onClick.AddListener(OnRerollClicked);
        ClearOverviewTexts();
        backGroundPanelTwo.SetActive(false);
        modifierOverview.SetActive(false);
    }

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
        UpdateRerollUI();
        Time.timeScale = 0;
    }
    
    private void OnRerollClicked()
    {
        if (ModifierManager.instance.RerollChoices())
        {
            ShowChoices(ModifierManager.instance.CurrentChoices);
        }
    }

    private void UpdateRerollUI()
    {
        int remaining = ModifierManager.instance.CurrentRerolls;

        if (rerollButton != null)
            rerollButton.interactable = remaining > 0;

        if (rerollButtonText != null)
            rerollButtonText.text = "Reroll (" +remaining+ ")";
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
        onChoiceSelected?.Invoke();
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

    public void TryOpenModifierOverview(bool isOpen)
    {
        if (isOpen)
        {
            ClearOverviewTexts();
            backGroundPanelTwo.SetActive(true);
            modifierOverview.SetActive(true);

            foreach (ActiveModifier mod in ModifierManager.instance.activeModifiers)
            {
                GameObject currentModText = Instantiate(textPrefab, textContainer);
                string durationText = mod.remainingDuration == 0 ? "Infinite" : mod.remainingDuration.ToString();
                currentModText.GetComponent<TMP_Text>().text = $"{mod.data.ModifierName} ({durationText})";
                spawnedOverviewTexts.Add(currentModText);
            }
        }
        else
        {
            backGroundPanelTwo.SetActive(false);
            modifierOverview.SetActive(false);
            ClearOverviewTexts();
        }
    }

    private void ClearOverviewTexts()
    {
        foreach (GameObject textObj in spawnedOverviewTexts)
        {
            if (textObj != null) Destroy(textObj);
        }
        spawnedOverviewTexts.Clear();
    }
}