using UnityEngine;

[CreateAssetMenu(fileName = "StealthSkill", menuName = "Scriptable Objects/StealthSkill")]
public class StealthSkill : CharacterSkill
{
    public override string Critical(Character character, Character enemy)
    {
        if (BattleManager.Instance.GetCurrentState() != BattleState.Exploration)
        {
            BattleManager.Instance.EndBattle();
        }
        character.Hide(Mathf.CeilToInt(character.GetAttribute(targetAttribute) + character.GetAttribute(Attribute.Intelligence)/5),character.GetAttribute(targetAttribute) + character.GetAttribute(Attribute.Intelligence));
        character.PlaySkillSound("Stealth");
        return base.Critical(character, enemy)+ $"No NPC notices you for {character.GetAttribute(targetAttribute) + character.GetAttribute(Attribute.Intelligence)} seconds (Exploration Mode), and the Battle Mode ends";
    }

    public override string Failure(Character character, Character enemy)
    {
        Character[] enemies = FindObjectsByType<EnemyCharacter>();
        for (int i = 0; i<enemies.Length;i++)
        {
            RollResult enemyReaction = enemies[i].MakeReactionRoll(Attribute.Intelligence);
            if (enemyReaction >= RollResult.Success)
            {
                character.StopHiding();
                return base.Failure(character, enemy) + $"{enemies[i].ToString()} rolls a Reaction Roll against their IQ and sucessed. You failed to hide.";
            }
        }
        character.Hide(Mathf.CeilToInt(character.GetAttribute(targetAttribute) / 5), character.GetAttribute(targetAttribute));
        character.PlaySkillSound("Stealth");
        return base.Failure(character, enemy) + $"All NPC roll a Reaction Roll against their IQ and fail. No NPC notices you for {character.GetAttribute(targetAttribute)} seconds (Exploration mode) or {Mathf.CeilToInt(character.GetAttribute(targetAttribute) / 5)} Turns (in Battle Mode).";
    }
    

    public override string Fumble(Character character, Character enemy)
    {
        BattleManager.Instance.TriggerBattle(true, true);
        character.StopHiding();
        character.PlaySkillSound("Stealth");
        return base.Fumble(character, enemy) + "You get noticed automatically, and any hostile NPC triggers the Battle Mode (in Exploration Mode) in response to your lack of finesse and discretion";
    }

    public override string Success(Character character, Character enemy)
    {
        character.PlaySkillSound("Stealth");
        character.Hide(Mathf.CeilToInt(character.GetAttribute(targetAttribute) / 5), character.GetAttribute(targetAttribute));
        return base.Success(character, enemy) + $"Success: No NPC notices you for {character.GetAttribute(targetAttribute)} seconds (Exploration mode) or {Mathf.CeilToInt(character.GetAttribute(targetAttribute) / 5)} Turns (in Battle Mode).";
    }
}
