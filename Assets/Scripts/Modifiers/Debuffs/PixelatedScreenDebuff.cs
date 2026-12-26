using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Debuffs/Pixelated Screen Debuff")]
public class PixelatedScreenDebuff : DebuffData
{
    public override void Apply(GlucksmannController glucksmann)
    {
        glucksmann.TogglePixelatedScreen(true);
    }

    public override void Remove(GlucksmannController glucksmann)
    {
        glucksmann.TogglePixelatedScreen(false);
    }
}