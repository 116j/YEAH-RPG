
using UnityEngine;
[CreateAssetMenu(fileName = "CharacterSkill", menuName = "Scriptable Objects/CharacterSkill")]
public class CharacterSkill : ScriptableObject
{
    public string skillName;
    public string skillInfo;
    public Attribute targetAttribute;
    public bool requireEnemy;
    public int Cost { get; private set; } = 2;

    public virtual Attribute GetTargetAttribute() => targetAttribute;

    public virtual string Success(Character character, Character enemy) => "Sucess: ";

    public virtual string Failure(Character character, Character enemy) => "Failure: ";

    public virtual string Critical(Character character, Character enemy) => "Critical: ";

    public virtual string Fumble(Character character, Character enemy) => "Fumble: ";

}
