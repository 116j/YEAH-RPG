public class ReduceMoveCostEffect : Effect
{
    int _speedModifier;
    public ReduceMoveCostEffect(int turns, int speedModifier) : base(turns)
    {
        _speedModifier = speedModifier;
    }

    public override void Apply(Character character)
    {
        character.ChangeMoveCost(_speedModifier);
    }

    protected override void RemoveEffect(Character character)
    {
        character.ChangeMoveCost(1f / _speedModifier);
    }
}
