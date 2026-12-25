using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Buffs/Long Jump On")]
public class LongJumpEnableBuff : BuffData
{
    public override void Apply(GlucksmannController glucksmann)
    {
        glucksmann.ToggleLongJumps(true);
    }

    public override void Remove(GlucksmannController glucksmann)
    {
        glucksmann.ToggleLongJumps(false);
    }
}