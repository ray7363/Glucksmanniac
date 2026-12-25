using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Buffs/Charge Shot On")]
public class ChargeShotEnableBuff : BuffData
{
    public override void Apply(GlucksmannController glucksmann)
    {
        glucksmann.ToggleCharging(true);
    }

    public override void Remove(GlucksmannController glucksmann)
    {
        glucksmann.ToggleCharging(false);
    }
}