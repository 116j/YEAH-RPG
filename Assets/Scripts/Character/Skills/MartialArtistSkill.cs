using UnityEngine;

[CreateAssetMenu(fileName = "MartialArtistSkill", menuName = "Scriptable Objects/MartialArtistSkill")]
public class MartialArtistSkill : AttackSkill
{
    public override string Critical(Character character, Character enemy)
    {
        enemy.AddEffect(new ReduceAttributeEffect(3, Attribute.ActionPoints, 2));
        return base.Critical(character, enemy) + "In addition to your success, you hit your target at a pressure points, halving its action points for 3 turns!";
    }

    public override string Fumble(Character character, Character enemy)
    {
        character.AddEffect(new DisableParryEffect(1));
        return base.Fumble(character, enemy)+ "In addition to your Failure, you miss your target and keep your guard open, being unable to defend against attacks until your next turn.";
    }
}
