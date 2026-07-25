using UnityEngine;

[CreateAssetMenu(fileName = "HonestyTrait", menuName = "Scriptable Objects/HonestyTrait")]
public class HonestyTrait : SpecialTrait
{
    public override void ApplyTrait(Character character)
    {
        character.SetHonesty();
    }
}
