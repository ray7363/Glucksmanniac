using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Buffs/Reload Time Buff")]
public class ReloadTimeBuff : BuffData
{
    [SerializeField] private float multiplier = 0.7f; // SET THIS TO A NUMBER BELOW 1 IDIOTA

    public override void Apply(GlucksmannController glucksmann)
    {
        glucksmann.ModifyReloadTime(multiplier);
    }

    public override void Remove(GlucksmannController glucksmann)
    {
        glucksmann.ModifyReloadTime(1f / multiplier);
    }
}