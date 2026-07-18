using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    bool _click;
    bool _doubleClick;
    Vector2 _mousePosition;

    public bool Click
    {
        get
        {
            if (_click)
            {
                _click = false;
                return !_inputLocked;
            }
            return false;
        }
    }

    public bool DoubleClick
    {
        get
        {
            if (_doubleClick)
            {
                _doubleClick = false;
                return !_inputLocked;
            }
            return false;
        }
    }

    public Vector2 MousePosition => _inputLocked ? Vector2.zero : _mousePosition;

    bool _inputLocked = false;

    public static PlayerInput Instance { get; private set; }

    void Awake()
    {
        if(Instance== null)
        {
            Instance = this;
        }
    }

    public void LockInput(bool enable)
    {
        _inputLocked = enable;
        _click = false;
        _doubleClick = false;
    }

    public void OnClick(InputValue inputValue)
    {
        _click = inputValue.isPressed;
    }

    public void OnDoubleClick(InputValue inputValue)
    {
        _doubleClick = true;
    }

    public void OnMousePosition(InputValue inputValue)
    {
        _mousePosition = inputValue.Get<Vector2>();
    }
}
