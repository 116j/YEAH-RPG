using UnityEngine;

[CreateAssetMenu(fileName = "ParryTrait", menuName = "Scriptable Objects/ParryTrait")]
public class ParryTrait : SpecialTrait
{
    public override void ApplyTrait(Character character)
    {
        character.SetParry(true);
    }
}
