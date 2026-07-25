using UnityEngine;

[CreateAssetMenu(fileName = "Trait", menuName = "Scriptable Objects/CharacterTrait")]
public class CharacterTrait : ScriptableObject {
    public string traitName;
    public string traitInfo;

    public Attribute bonusAttribute;
    public float bonus;

    public Attribute malusAttribute;
    public float malus;
}
