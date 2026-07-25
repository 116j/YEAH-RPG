using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameLog : MonoBehaviour
{
    [SerializeField]
    GameObject _logUnitPrefab;
    [SerializeField]
    Transform _logContent;

    public static GameLog Instance { get; private set; }

    ScrollRect _scroll;
    RectTransform _scrollRect;

    float _minWindowSize = 19.5f;
    float _maxWindowSize = 300f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    private void Start()
    {
        _scroll = GetComponent<ScrollRect>();
        _scrollRect = _scroll.gameObject.GetComponent<RectTransform>();
    }

    public void AddLog(string logData)
    {
        GameObject logUnit = Instantiate(_logUnitPrefab, _logContent);
        TextMeshProUGUI logText = logUnit.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        logText.text = logData;
        AlignText(logText);
    }

    public void ChangeLogSize(bool expand)
    {
        _scrollRect.sizeDelta = new Vector2(_scrollRect.sizeDelta.x, expand ? _maxWindowSize : _minWindowSize);
        _scroll.verticalScrollbar.gameObject.SetActive(expand);
    }

    public void ClearLog()
    {
        foreach (Transform child in _logContent)
        {
            Destroy(child.gameObject);
        }

        _logContent.DetachChildren();
        _scroll.verticalNormalizedPosition = 0;
    }

    void AlignText(TextMeshProUGUI text)
    {
        int characterCount = text.text.Length;
        float fontSize = text.fontSize;
        float lineHeight = fontSize * 1.2f;
        float maxWidth = text.rectTransform.rect.width;
        int charsPerLine = Mathf.FloorToInt(maxWidth / (fontSize * 0.6f));
        int lines = Mathf.Max(1, Mathf.CeilToInt((float)characterCount / charsPerLine));
        float estimatedHeight = lines * lineHeight;

        text.transform.parent.gameObject.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, estimatedHeight + 20);
        text.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, estimatedHeight);
        LayoutRebuilder.ForceRebuildLayoutImmediate(_scroll.content);
        Canvas.ForceUpdateCanvases();

        StartCoroutine(ScrollToBottomCoroutine());
    }


    private IEnumerator ScrollToBottomCoroutine()
    {
        yield return new WaitForEndOfFrame();
        _scroll.verticalNormalizedPosition = 0f;

    }
}
