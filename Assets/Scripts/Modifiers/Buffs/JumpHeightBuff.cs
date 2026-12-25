using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Buffs/Jump Height Buff")]
public class JumpHeightBuff : BuffData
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