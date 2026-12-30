using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ModifierManager : MonoBehaviour
{
    public static ModifierManager instance;
    
    [Header("Modifier Pools")]
    [SerializeField] private BuffData[] buffs;
    [SerializeField] private DebuffData[] debuffs;

    [Header("References")]
    [SerializeField] private GlucksmannController glucksmann;

    [Header("Reroll settings")] 
    [SerializeField] private int maxRerolls = 3;
    private int currentRerolls;
    public int CurrentRerolls => currentRerolls;

    public List<ActiveModifier> activeModifiers = new List<ActiveModifier>();
    private ModifierChoice[] currentChoices = new ModifierChoice[2];

    public ModifierChoice[] CurrentChoices => currentChoices;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        ResetRerolls();
    }

    public void ResetRerolls()
    {
        currentRerolls = maxRerolls;
    }
    
    public bool RerollChoices()
    {
        if (currentRerolls <= 0) return false;

        currentRerolls--;
        GenerateChoices();
        return true;
    }
    
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        glucksmann = FindAnyObjectByType<GlucksmannController>();

        if (glucksmann == null) return;
        
        foreach (ActiveModifier modifier in activeModifiers)
        {
            modifier.data.Apply(glucksmann);
        }
    }
    
    public void GenerateChoices()
    {
        List<ModifierChoice> possibleChoices = new List<ModifierChoice>();

        foreach (BuffData buff in buffs)
        {
            if (IsPermanentModifierActive(buff)) continue;

            foreach (DebuffData debuff in debuffs)
            {
                if (IsPermanentModifierActive(debuff)) continue;
                if (buff.Category == debuff.Category) continue;

                possibleChoices.Add(new ModifierChoice(buff, debuff));
            }
        }

        currentChoices[0] = null;
        currentChoices[1] = null;

        for (int i = 0; i < 2 && possibleChoices.Count > 0; i++)
        {
            int index = Random.Range(0, possibleChoices.Count);
            ModifierChoice choice = possibleChoices[index];
            currentChoices[i] = choice;
            possibleChoices.RemoveAll(x => x.buff == choice.buff || x.debuff == choice.debuff);
        }
    }

    private bool IsPermanentModifierActive(ModifierData modifier)
    {
        foreach (ActiveModifier active in activeModifiers)
        {
            if (active.data == modifier && modifier.Duration == 0)
            {
                return true;
            }
        }
        return false;
    }
    
    /*private bool IsBuffCategoryAvailable(ModifierCategory category)
    {
        foreach (ActiveModifier modifier in activeModifiers)
        {
            if (modifier.data is BuffData && modifier.data.Category == category)
                return false;
        }
        return true;
    }

    private bool IsDebuffCategoryAvailable(ModifierCategory category)
    {
        foreach (ActiveModifier modifier in activeModifiers)
        {
            if (modifier.data is DebuffData && modifier.data.Category == category)
                return false;
        }
        return true;
    }*/
    
    
    public void ApplyChoice(int index)
    {
        if (index < 0 || index >= currentChoices.Length)
            return;

        ModifierChoice choice = currentChoices[index];

        if (choice == null)
            return;

        ApplyModifier(choice.buff);
        ApplyModifier(choice.debuff);

        currentChoices[0] = null;
        currentChoices[1] = null;
    }

    private void ApplyModifier(ModifierData modifier)
    {
        foreach (ActiveModifier active in activeModifiers)
        {
            if (active.data == modifier)
            {
                if (active.remainingDuration > 0 && modifier.Duration > 0)
                {
                    active.remainingDuration += modifier.Duration;
                }
                return;
            }
        }

        modifier.Apply(glucksmann);
        activeModifiers.Add(new ActiveModifier(modifier, modifier.Duration));
    }

    public void AdvanceModifiers()
    {
        for (int i = activeModifiers.Count - 1; i >= 0; i--)
        {
            ActiveModifier modifier = activeModifiers[i];

            if (modifier.remainingDuration == 0)
                continue;

            modifier.remainingDuration--;

            if (modifier.remainingDuration <= 0)
            {
                modifier.data.Remove(glucksmann);
                activeModifiers.RemoveAt(i);
            }
        }
    }
    
    public void ResetRun()
    {
        if (glucksmann != null)
        {
            foreach (ActiveModifier modifier in activeModifiers)
            {
                modifier.data.Remove(glucksmann);
            }
        }

        activeModifiers.Clear();
        currentChoices[0] = null;
        currentChoices[1] = null;
        ResetRerolls();
    }
}