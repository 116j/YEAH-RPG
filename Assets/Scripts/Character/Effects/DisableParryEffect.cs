public class DisableParryEffect : Effect
{
    public DisableParryEffect(int turns) : base(turns)
    {
    }

    public override void Apply(Character character)
    {
        character.SetParry(false);
    }

    protected override void RemoveEffect(Character character)
    {
        character.SetParry(true);
    }
}
