using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Debuffs/Cardinal Movement Debuff")]
public class CardinalMovementDebuff : DebuffData
{
    public override void Apply(GlucksmannController glucksmann)
    {
        glucksmann.ToggleCardinalMovement(true);
    }

    public override void Remove(GlucksmannController glucksmann)
    {
        glucksmann.ToggleCardinalMovement(false);
    }
}