using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Buffs/Gravity Buff")]
public class GravityBuff : BuffData
{
    [SerializeField] private float multiplier = 0.7f; // SET THIS TO A NUMBER BELOW 1 IDIOTA

    public override void Apply(GlucksmannController glucksmann)
    {
        glucksmann.ModifyGravity(multiplier);
    }

    public override void Remove(GlucksmannController glucksmann)
    {
        glucksmann.ModifyGravity(1f / multiplier);
    }
}