using UnityEngine;

[CreateAssetMenu(menuName = "Modifiers/Debuffs/Whatsapp Debuff")]
public class WhatsappDebuff : DebuffData
{
    public override void Apply(GlucksmannController glucksmann)
    {
        glucksmann.ToggleWhatsappToBreakSilence(true);
    }

    public override void Remove(GlucksmannController glucksmann)
    {
        glucksmann.ToggleWhatsappToBreakSilence(false);
    }
}