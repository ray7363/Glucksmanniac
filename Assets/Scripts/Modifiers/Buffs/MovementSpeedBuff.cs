using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Buffs/Movement Speed")]
public class MovementSpeedBuff : BuffData
{
    [SerializeField] private float multiplier;

    public override void Apply(GlucksmannController glucksmann)
    {
        glucksmann.ModifyMoveSpeed(multiplier);
    }

    public override void Remove(GlucksmannController glucksmann)
    {
        glucksmann.ModifyMoveSpeed(1f / multiplier);
    }
}