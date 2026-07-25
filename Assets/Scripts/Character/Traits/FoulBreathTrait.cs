using UnityEngine;

[CreateAssetMenu(fileName = "FoulBreathTrait", menuName = "Scriptable Objects/FoulBreathTrait")]
public class FoulBreathTrait : SpecialTrait
{
    public override void ApplyTrait(Character character)
    {
        character.AddFoulBreath();
    }
}
