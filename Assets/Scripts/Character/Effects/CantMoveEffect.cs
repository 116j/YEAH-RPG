using UnityEngine;

public class CantMoveEffect : Effect
{
    public CantMoveEffect(int turns) : base(turns)
    {
    }

    public override void Apply(Character character)
    {
        character.SetMove(false);
    }

    protected override void RemoveEffect(Character character)
    {
        character.SetMove(true);
    }
}
