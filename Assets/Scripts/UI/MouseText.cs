using TMPro;
using UnityEngine;

public class MouseText : MonoBehaviour
{
    [SerializeField]
    Vector2 _offset;

    TextMeshProUGUI _text;

    private void Start()
    {
        _text =  GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        if (PlayerInput.Instance!=null &&!PlayerInput.Instance.InputLocked)
        {
            transform.position = PlayerInput.Instance.MousePosition + _offset;
        }
        else
        {
            SetActive(false);
        }
    }

    public void SetActive(bool active)
    {
        if (_text == null)
        {
            _text = GetComponent<TextMeshProUGUI>();
        }
        _text.enabled = active;
    }

    public void SetText(string text)
    {
        if(_text == null)
        {
            _text = GetComponent<TextMeshProUGUI>();
        }
        _text.text = text;
    }
}
