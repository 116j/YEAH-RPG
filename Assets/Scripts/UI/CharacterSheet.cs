using TMPro;
using UnityEngine;

public class CharacterSheet : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI _skillsTest;
    [SerializeField]
    TextMeshProUGUI _attributesText;

    void Start()
    {
        SetCharacterInfo(true);
    }

    public void SetCharacterInfo(bool openSheet)
    {
        if (openSheet)
        {
            _skillsTest.text = PlayerCharacter.Instance.GetCharacterSkillsInfo();
            _attributesText.text = PlayerCharacter.Instance.GetCharacterAttributesInfo();
        }
    }
}
