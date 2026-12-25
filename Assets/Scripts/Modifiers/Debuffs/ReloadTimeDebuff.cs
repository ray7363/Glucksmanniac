using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Debuffs/Reload Time Debuff")]
public class ReloadTimeDebuff : DebuffData
{
    [SerializeField] private float multiplier = 1.5f; // SET THIS TO A NUMBER ABOVE 1 IDIOTA

    public override void Apply(GlucksmannController glucksmann)
    {
        glucksmann.ModifyReloadTime(multiplier);
    }

    public override void Remove(GlucksmannController glucksmann)
    {
        glucksmann.ModifyReloadTime(1f / multiplier);
    }
}