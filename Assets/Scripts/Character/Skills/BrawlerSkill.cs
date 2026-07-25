using UnityEngine;

[CreateAssetMenu(fileName = "BrawlerSkill", menuName = "Scriptable Objects/BrawlerSkill")]
public class BrawlerSkill : AttackSkill
{
    public override string Critical(Character character, Character enemy)
    {
        enemy.AddEffect(new StunEffect(1));
        int damage = GetDamage(character);
        if (enemy is EnemyCharacter)
        {
            (enemy as EnemyCharacter).ApplliedSkill(typeof(AttackSkill), RollResult.Critical);
        }
        character.PlaySkillSound("Brawler_Hit_Success");
        return base.Critical(character, enemy) + $"You hit your target at {damage} HP and stun it!\r\n" + enemy.Damage(damage, true);
    }

    public override string Fumble(Character character, Character enemy)
    {
        ;
        character.ChangeActionPoints(-1);
        return base.Fumble(character, enemy) + "You miss and fall to the ground, losing 1 HP and 1 AP in the process\r\n"+ character.Damage(1);
    }
}
