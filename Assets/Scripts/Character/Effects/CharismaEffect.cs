using UnityEngine;

public class CharismaEffect : Effect
{
    int _charismaBonus;
    Character _charismaTarget;

    public CharismaEffect(int turns, int bonus, Character target) : base(turns)
    {
        _charismaTarget = target;
        _charismaBonus = bonus;
    }

    public override void Apply(Character character)
    {
        character.SetCharismaBonus(_charismaBonus, _charismaTarget);
    }

    protected override void RemoveEffect(Character character)
    {
        character.SetCharismaBonus(0, _charismaTarget);
    }
}
