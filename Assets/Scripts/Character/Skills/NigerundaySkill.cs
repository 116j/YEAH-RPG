using UnityEngine;

[CreateAssetMenu(fileName = "NigerundaySkill", menuName = "Scriptable Objects/NigerundaySkill")]
public class NigerundaySkill : CharacterSkill
{
    public override string Critical(Character character, Character enemy)
    {
        character.AddEffect(new ReduceMoveCostEffect(1, 3));
        character.PlaySkillSound("Nigeru");
        return base.Critical(character, enemy)+ "You can move thrice as far for the same action point cost.";
    }

    public override string Failure(Character character, Character enemy)
    {
        return base.Failure(character, enemy) + "Nothing changes.";
    }

    public override string Fumble(Character character, Character enemy)
    {
        character.PlaySkillSound("Nigeru");
        character.AddEffect(new CantMoveEffect(1));
        return base.Fumble(character, enemy) + "You can’t move until the end of the turn.";
    }

    public override string Success(Character character, Character enemy)
    {
        character.PlaySkillSound("Nigeru");
        character.AddEffect(new ReduceMoveCostEffect(1, 2));
        return base.Success(character, enemy)+ "You can move twice as far for the same action point cost.";
    }
}
