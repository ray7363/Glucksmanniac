[System.Serializable]
public class ActiveModifier
{
    public ModifierData data;
    public int remainingDuration;

    public ActiveModifier(ModifierData data, int duration)
    {
        this.data = data;
        remainingDuration = duration;
    }
}