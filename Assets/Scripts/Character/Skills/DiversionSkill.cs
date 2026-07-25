using UnityEngine;

[CreateAssetMenu(fileName = "DiversionSkill", menuName = "Scriptable Objects/DiversionSkill")]
public class DiversionSkill : CharacterSkill
{
    public override Attribute GetTargetAttribute()
    {
        targetAttribute = (Attribute)Random.Range(1, (int)Attribute.Health + 1);
        return targetAttribute;
    }

    public override string Critical(Character character, Character enemy)
    {
        if (BattleManager.Instance.GetCurrentState() != BattleState.Exploration)
        {
            (enemy as EnemyCharacter)?.SetHostile(false);
        }
        if (enemy is EnemyCharacter)
        {
            (enemy as EnemyCharacter).SetAttackable(false);
            (enemy as EnemyCharacter).ApplliedSkill(typeof(DiversionSkill), RollResult.Critical);
        }
        character.PlaySkillSound("Diversion_Boa");
        return base.Critical(character, enemy) + $"BOA TARDE AMIGO! Now {enemy.ToString()} is your pal and won’t ever initiate a battle again.";
    }

    public override string Failure(Character character, Character enemy)
    {
        return base.Failure(character, enemy) + "Nothing happens.";
    }

    public override string Fumble(Character character, Character enemy)
    {
        character.Damage(Mathf.CeilToInt(character.CurrentHP / 2));
        character.PlaySkillSound("Diversion_Oops");
        return base.Fumble(character, enemy) + "Oops I did it again. Your character loses half their HP.";
    }

    public override string Success(Character character, Character enemy)
    {
        enemy.AddEffect(new ReduceAttributeEffect(3, 30, targetAttribute, 2));
        if (enemy is EnemyCharacter)
        {
            (enemy as EnemyCharacter).ApplliedSkill(typeof(DiversionSkill), RollResult.Success);
        }
        switch (targetAttribute)
        {
            case Attribute.Strengh:
                character.PlaySkillSound("Diversion_Noodle");
                return base.Success(character, enemy) + $"Noodle arms: {enemy.ToString()} loses half its ST (rounded down) for 30 seconds (Exploration Mode) or 3 turns (Battle Mode) due to… I don’t know, lack of protein? Broken bones? Something that “never happened before”? Anyway, ST malus to the target!\r\n";
            case Attribute.Dexterity:
                character.PlaySkillSound("Diversion_Oozy");
                return base.Success(character, enemy) + $"Oozy doozy: {enemy.ToString()} loses half its DX (rounded down) for 30 seconds (Exploration Mode) or 3 turns (Battle Mode) due to some kind of sedative.";
            case Attribute.Intelligence:
                character.PlaySkillSound("Diversion_Smells");
                return base.Success(character, enemy) + $"Smells like teen... whatever: {enemy.ToString()} loses half its IQ (rounded down) for 30 seconds (Exploration Mode) or 3 turns (Battle Mode), due to some foul odor.";
            case Attribute.Health:
                character.PlaySkillSound("Diversion_We");
                return base.Success(character, enemy) + $"We are Venom: {enemy.ToString()} loses half its HT (rounded down) for 30 seconds (Exploration Mode) or 3 turns (Battle Mode).";
        }

        return base.Success(character, enemy);
    }
}
