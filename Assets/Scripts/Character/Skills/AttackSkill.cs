using UnityEngine;

[CreateAssetMenu(fileName = "AttackSkill", menuName = "Scriptable Objects/AttackSkill")]
public class AttackSkill : CharacterSkill
{
    public int _attackDice;

    public override string Fumble(Character character, Character enemy)
    {
        character.PlaySkillSound("Brawler_Hit_Fail");
        return base.Fumble(character, enemy);
    }

    public override string Failure(Character character, Character enemy)
    {
        character.PlaySkillSound("Brawler_Hit_Fail");
        return base.Failure(character, enemy) + "You missed your target!";
    }

    public override string Success(Character character, Character enemy)
    {
        int damage = GetDamage(character); 
        if(enemy is EnemyCharacter)
        {
            (enemy as EnemyCharacter).ApplliedSkill(typeof(AttackSkill), RollResult.Success);
        }
        character.PlaySkillSound("Brawler_Hit_Success");
        return base.Success(character, enemy) + $"You hit your target at {damage} HP!\r\n"+ enemy.Damage(damage, true);
    }

    public override string Critical(Character character, Character enemy)
    {
        int damage = GetDamage(character);
        if (enemy is EnemyCharacter)
        {
            (enemy as EnemyCharacter).ApplliedSkill(typeof(AttackSkill), RollResult.Critical);
        }
        character.PlaySkillSound("Brawler_Hit_Success");
        return base.Critical(character, enemy) + $"You hit your target at {damage} HP!\r\n" + enemy.Damage(damage, true);
    }

    protected int GetDamage(Character character)
    {
        return Random.Range(1, _attackDice + 1) + Mathf.CeilToInt(character.GetAttribute(targetAttribute) / 5);
    }
}
