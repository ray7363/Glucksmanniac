using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Buffs/Damage Buff")]
public class DoubleDamageBuff : BuffData
{
    public override void Apply(GlucksmannController glucksmann)
    {
        glucksmann.ToggleDamageBoost(true);
    }

    public override void Remove(GlucksmannController glucksmann)
    {
        glucksmann.ToggleDamageBoost(false);
    }
}