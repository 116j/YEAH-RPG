using TMPro;
using UnityEngine;

public class TraitsList : MonoBehaviour
{
    [SerializeField]
    GameObject _traitPrefab;

    void Start()
    {
        if (PlayerCharacter.Instance.Skills != null)
        {
            foreach (var trait in PlayerCharacter.Instance.Traits)
            {
                GameObject traitObj = Instantiate(_traitPrefab, transform);
                traitObj.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = trait.traitName;
                traitObj.GetComponent<InfoWindow>().SetInfoText(trait.traitName + "\r\n" + trait.traitInfo);
            }
        }
    }
}
