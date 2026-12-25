[System.Serializable]
public class ModifierChoice
{
    public BuffData buff;
    public DebuffData debuff;

    public ModifierChoice(BuffData buff, DebuffData debuff)
    {
        this.buff = buff;
        this.debuff = debuff;
    }
}