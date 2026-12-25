using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Debuffs/Movement Speed Debuff")]
public class MovementSpeedDebuff : DebuffData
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