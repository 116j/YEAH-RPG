using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class InfoWindow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    TextMeshProUGUI _infoText;

    GameObject _infoWindow;

    private void Start()
    {
        _infoWindow = _infoText.transform.parent.gameObject;
    }

    public void SetInfoText(string infoText)
    {
        int characterCount = infoText.Length;
        float fontSize = _infoText.fontSize;
        float lineHeight = fontSize * 1.2f;
        float maxWidth = _infoText.rectTransform.rect.width;
        int charsPerLine = Mathf.FloorToInt(maxWidth / (fontSize * 0.6f));
        int lines = Mathf.Max(1, Mathf.CeilToInt((float)characterCount / charsPerLine));
        float estimatedHeight = lines * lineHeight;

        _infoText.transform.parent.gameObject.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, estimatedHeight + 50);
        _infoText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, estimatedHeight);
        _infoText.text = infoText;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _infoWindow.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _infoWindow.SetActive(false);
    }
}
