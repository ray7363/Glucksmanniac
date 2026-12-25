using UnityEngine;

public abstract class ModifierData : ScriptableObject
{
    [SerializeField] private string modifierName;
    [TextArea, SerializeField] private string description;
    [SerializeField] private ModifierCategory category;
    [Min(0), SerializeField] private int duration;

    public string ModifierName => modifierName;
    public string Description => description;
    public ModifierCategory Category => category;
    public int Duration => duration;

    public abstract void Apply(GlucksmannController glucksmann);
    public abstract void Remove(GlucksmannController glucksmann);
}