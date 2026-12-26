using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Debuffs/Impact Frames Debuff")]
public class ImpactFramesDebuff : DebuffData
{
    public override void Apply(GlucksmannController glucksmann)
    {
        glucksmann.ToggleImpactFrames(true);
    }

    public override void Remove(GlucksmannController glucksmann)
    {
        glucksmann.ToggleImpactFrames(false);
    }
}