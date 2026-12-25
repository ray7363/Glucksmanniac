using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModifierChoiceUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text choiceTitle;
    [SerializeField] private TMP_Text buffTitle;
    [SerializeField] private TMP_Text buffDescription;
    [SerializeField] private TMP_Text debuffTitle;
    [SerializeField] private TMP_Text debuffDescription;
    [SerializeField] private Button selectButton;

    private int choiceIndex;
    private Action<int> onSelected;

    private void Awake()
    {
        selectButton.onClick.AddListener(Select);
    }

    public void Setup(ModifierChoice choice, int index, Action<int> callback)
    {
        choiceIndex = index;
        onSelected = callback;

        choiceTitle.text = "Choice " + (index + 1);

        buffTitle.text = choice.buff.ModifierName;
        buffDescription.text = choice.buff.Description;

        debuffTitle.text = choice.debuff.ModifierName;
        debuffDescription.text = choice.debuff.Description;
    }

    private void Select() => onSelected?.Invoke(choiceIndex);
}