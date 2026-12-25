using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Debuffs/Fall Speed Debuff")]
public class FallSpeedDebuff : DebuffData
{
    [SerializeField] private float multiplier = 2f; // SET THIS TO A NUMBER ABOVE 1 IDIOTA TU PUTA MADRE

    public override void Apply(GlucksmannController glucksmann)
    {
        glucksmann.ModifyMaxFallSpeed(multiplier);
    }

    public override void Remove(GlucksmannController glucksmann)
    {
        glucksmann.ModifyMaxFallSpeed(1f / multiplier);
    }
}