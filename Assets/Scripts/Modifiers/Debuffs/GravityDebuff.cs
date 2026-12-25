using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Debuffs/Gravity Debuff")]
public class GravityDebuff : DebuffData
{
    [SerializeField] private float multiplier = 1.5f; // SET THIS TO A NUMBER ABOVE 1 IDIOTA

    public override void Apply(GlucksmannController glucksmann)
    {
        glucksmann.ModifyGravity(multiplier);
    }

    public override void Remove(GlucksmannController glucksmann)
    {
        glucksmann.ModifyGravity(1f / multiplier);
    }
}