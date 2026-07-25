using UnityEngine;

[CreateAssetMenu(fileName = "NegociationSkill", menuName = "Scriptable Objects/NegociationSkill")]
public class NegociationSkill : CharacterSkill
{
    public override string Critical(Character character, Character enemy)
    {
        (enemy as EnemyCharacter).SetHostile(false);
        (enemy as EnemyCharacter).SetAttackable(false);
        BattleManager.Instance.EndBattle();
        if (enemy is EnemyCharacter)
        {
            (enemy as EnemyCharacter).ApplliedSkill(typeof(NegociationSkill), RollResult.Critical);
        }
        else
        {
            PlayerCharacter.Instance.AddEffect(new CharismaEffect(1, -4, enemy));
        }
        character.PlaySkillSound("Charisma");
        return base.Critical(character, enemy) + $"{enemy.ToString()} agrees on whatever you said.";
    }

    public override string Failure(Character character, Character enemy)
    {
        character.PlaySkillSound("Charisma");

        if (enemy is EnemyCharacter)
        {
            if (character.GetCharacterReputation(enemy) < -2)
            {
                (enemy as EnemyCharacter).SetAttackable(true);
                (enemy as EnemyCharacter).SetHostile(true);
                BattleManager.Instance.StartBattle(true, enemy as EnemyCharacter);
                PlayerCharacter.Instance.AddEffect(new CharismaEffect(-1, -14, enemy));
                return base.Failure(character, enemy) + $"Your reputation is very low. {enemy.ToString()} refutes whatever you said and refuses to deal with you anymore.";
            }
            PlayerCharacter.Instance.AddEffect(new CharismaEffect(1, -1, enemy));
        }
        else
        {
            PlayerCharacter.Instance.AddEffect(new CharismaEffect(1, 1, enemy));
        }
        return base.Failure(character, enemy) + $"{enemy.ToString()} considers what you said negatively.";
    }

    public override string Fumble(Character character, Character enemy)
    {
        if (enemy is EnemyCharacter)
        {
            (enemy as EnemyCharacter).SetAttackable(true);
            (enemy as EnemyCharacter).SetHostile(true);
            BattleManager.Instance.StartBattle(true, enemy as EnemyCharacter);
            PlayerCharacter.Instance.AddEffect(new CharismaEffect(-1, -14, enemy));
        }
        else
        {
            (enemy as EnemyCharacter).SetHostile(false);
            PlayerCharacter.Instance.AddEffect(new CharismaEffect(1, 4, enemy));
        }
        character.PlaySkillSound("Charisma");
        return base.Fumble(character, enemy) + $"{enemy.ToString()} refutes whatever you said and refuses to deal with you anymore.";
    }

    public override string Success(Character character, Character enemy)
    {
        character.PlaySkillSound("Charisma");
        if (enemy is EnemyCharacter)
        {
            if (character.GetCharacterReputation(enemy) < -2)
            {
                (enemy as EnemyCharacter).SetHostile(false);
                (enemy as EnemyCharacter).SetAttackable(false);
                (enemy as EnemyCharacter).ApplliedSkill(typeof(NegociationSkill), RollResult.Success);
                return base.Success(character, enemy) + $"Your reputation is pretty high! {enemy.ToString()} agrees on whatever you said.";
            }
                (enemy as EnemyCharacter).ApplliedSkill(typeof(NegociationSkill), RollResult.Success);
            PlayerCharacter.Instance.AddEffect(new CharismaEffect(1, 1, enemy));
        }
        else
        {
            PlayerCharacter.Instance.AddEffect(new CharismaEffect(1, -1, enemy));
        }
        return base.Success(character, enemy) + $"{enemy.ToString()} considers what you said positively.";
    }
}
