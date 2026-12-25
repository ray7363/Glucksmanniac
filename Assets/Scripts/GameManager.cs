using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private ModifierManager modManager;
    [SerializeField] private ModifierSelectionUI modifierSelectionUI;
    
    private void Start()
    {
        TestModifierSelection();
    }

    private void TestModifierSelection()
    {
        modManager.GenerateChoices();

        ModifierChoice[] choices = modManager.CurrentChoices;

        Debug.Log($"Choice 1: {choices[0]?.buff?.ModifierName} + {choices[0]?.debuff?.ModifierName}");
        Debug.Log($"Choice 2: {choices[1]?.buff?.ModifierName} + {choices[1]?.debuff?.ModifierName}");

        modifierSelectionUI.ShowChoices(choices);
    }
    private void OnLevelCompleted()
    {
        modManager.AdvanceModifiers();
        modManager.GenerateChoices();

        modifierSelectionUI.ShowChoices(modManager.CurrentChoices);
    }

    public void SelectModifier(int index)
    {
        modManager.ApplyChoice(index);

        // StartNextLevel();
    }
}
