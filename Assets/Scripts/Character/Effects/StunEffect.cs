public class StunEffect : Effect
{
    public StunEffect(int turns) : base(turns)
    {
    }

    public override void Apply(Character character)
    {
        character.SetStun(true);
    }

    protected override void RemoveEffect(Character character)
    {
        character.SetStun(false);
    }
}
