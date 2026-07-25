using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ActionsMenu : MonoBehaviour
{
    [SerializeField]
    GameObject _skillPrefab;

    void Start()
    {
        if (PlayerCharacter.Instance.Skills != null)
        {
            foreach (var skill in PlayerCharacter.Instance.Skills)
            {
                GameObject skillObj = Instantiate(_skillPrefab, transform);
                skillObj.GetComponent<Button>().onClick.AddListener(() =>
                {
                    UIManager.Instance.SelectButtonSound();
                    PlayerCharacter.Instance.SetSkill(skill).Forget();
                });
                skillObj.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = skill.skillName;
                skillObj.GetComponent<InfoWindow>().SetInfoText(skill.skillName + " (-2 AP)\r\n" + skill.skillInfo);
            }
        }
    }
}
