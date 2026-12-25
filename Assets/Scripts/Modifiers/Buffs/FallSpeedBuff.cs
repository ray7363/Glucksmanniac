using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Buffs/Fall Speed Buff")]
public class FallSpeedBuff : BuffData
{
    [SerializeField] private float multiplier = 0.3f; // SET THIS TO A NUMBER BELOW 1 IDIOTA

    public override void Apply(GlucksmannController glucksmann)
    {
        glucksmann.ModifyMaxFallSpeed(multiplier);
    }

    public override void Remove(GlucksmannController glucksmann)
    {
        glucksmann.ModifyMaxFallSpeed(1f / multiplier);
    }
}