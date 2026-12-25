using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Debuffs/Jump Height Debuff")]
public class JumpHeightDebuff : DebuffData
{
    [SerializeField] private float multiplier;

    public override void Apply(GlucksmannController glucksmann)
    {
        glucksmann.ModifyJumpSpeed(multiplier);
    }

    public override void Remove(GlucksmannController glucksmann)
    {
        glucksmann.ModifyJumpSpeed(1f / multiplier);
    }
}