using UnityEngine;

[CreateAssetMenu(fileName = "RulesLawyerTrait", menuName = "Scriptable Objects/RulesLawyerTrait")]
public class RulesLawyerTrait : SpecialTrait
{
    public override void ApplyTrait(Character character)
    {
        character.AddObjection();
    }
}
