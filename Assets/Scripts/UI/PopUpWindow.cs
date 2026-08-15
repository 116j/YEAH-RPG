using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopUpWindow : MonoBehaviour
{
    public static PopUpWindow Instance { get; set; }

    TextMeshProUGUI _text;
    Image _window;

    bool _active;
    float _popUpTime;
    float _popUpTimer;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    private void Start()
    {
        _text = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        _window = GetComponent<Image>();
    }

    private void Update()
    {
        if(_active && _popUpTime > 0)
        {
            _popUpTimer += Time.deltaTime;
            if (_popUpTimer >= _popUpTime)
            {
                CloseMessage();
            }
        }
    }

    public void PopUpMessage(string text, float duration)
    {
        _text.text = text;
        _window.enabled = true;
        _text.gameObject.SetActive(true);
        _popUpTime = duration;
        _active = true;
    }

    public void PopUpMessage(string text)
    {
        _text.text = text;
        _window.enabled = true;
        _text.gameObject.SetActive(true);
        _popUpTime = 3f;
        _active = true;
    }

    public void CloseMessage()
    {
        if (PlayerCharacter.Instance.SkillSelected)
        {
            PopUpMessage("Choose a target\r\nPress RMB to cancel", -1);
            return;
        }
        _active = false;
        _popUpTimer = 0;
        _window.enabled = false;
        _text.gameObject.SetActive(false);
    }
}
