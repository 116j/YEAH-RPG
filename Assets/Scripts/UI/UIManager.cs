using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Layouts")]
    [SerializeField]
    GameObject _mainMenuLayout;
    [SerializeField]
    GameObject _pauseMenuLayout;
    [SerializeField]
    GameObject _characterCreationLayout;
    [SerializeField]
    GameObject _characterSheetLayout;
    [SerializeField]
    GameObject _actionsMenuLayout;
    [SerializeField]
    GameObject _dieLayout;
    [SerializeField]
    GameObject _objectionWindow;
    [SerializeField]
    GameObject _endGame;
    [SerializeField]
    GameObject _hiddenEndGame;

    [Header("Colors")]
    [SerializeField]
    Color _selectButtonColor;
    [SerializeField]
    Color _deselectButtonColor;

    AudioSource _audio;

    public static UIManager Instance { get; private set; }

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    private void Start()
    {
        _audio = GetComponent<AudioSource>();
    }

    public void OpenEndGame(bool hidden)
    {
        if (hidden)
        {
            _hiddenEndGame.SetActive(true);
        }
        else
        {
            _endGame.SetActive(true);
        }
    }

    public void CharacterCreation(bool open)
    {
        _characterCreationLayout.SetActive(open);
    }

    public void CharacterSheet(Image button)
    {
        if (_characterSheetLayout.activeInHierarchy)
        {
            DeselectButton(button);
        }
        else
        {
            SelectButton(button);
            _pauseMenuLayout.SetActive(false);
            _actionsMenuLayout.SetActive(false);
        }
            _characterSheetLayout.SetActive(!_characterSheetLayout.activeInHierarchy && !(_endGame.activeInHierarchy|| _hiddenEndGame.activeInHierarchy || _dieLayout.activeInHierarchy));
    }

    public void ObjectionWindow(bool open, string objection= "")
    {
        _objectionWindow.SetActive(open);
        if (open)
        {
            _objectionWindow.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = objection;
        }
    }

    public bool ObjectionOpened() => _objectionWindow.activeInHierarchy;

    public void ChooseObjectReroll()
    {
        PlayerCharacter.Instance.ChooseReroll();
    }

    public void ChooseObjectCancel()
    {
        PlayerCharacter.Instance.ChooseCancel();
    }

    public void Pause(Image button)
    {
        if (_pauseMenuLayout.activeInHierarchy)
        {
            DeselectButton(button);
        }
        else
        {
            SelectButton(button);
            _characterSheetLayout.SetActive(false);
            _actionsMenuLayout.SetActive(false);
        }
        _pauseMenuLayout.SetActive(!_pauseMenuLayout.activeInHierarchy && !(_endGame.activeInHierarchy || _hiddenEndGame.activeInHierarchy || _dieLayout.activeInHierarchy));
    }

    public void StartGame()
    {
        _characterCreationLayout.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void MainMenu(bool open)
    {
        _mainMenuLayout.SetActive(open);
        if(open)
        {
            SceneManager.LoadScene(0);
        }
    }

    public void ActionsMenu(Image button)
    {
        if (_actionsMenuLayout.activeInHierarchy)
        {
            DeselectButton(button);
        }
        else
        {
            SelectButton(button);
            _characterSheetLayout.SetActive(false);
            _pauseMenuLayout.SetActive(false);
        }
        _actionsMenuLayout.SetActive(!_actionsMenuLayout.activeInHierarchy && !(_endGame.activeInHierarchy || _hiddenEndGame.activeInHierarchy || _dieLayout.activeInHierarchy));
    }

    public void SelectButton(Image button)
    {
        button.color = _selectButtonColor;
    }

    public void DeselectButton(Image button)
    {
        button.color = _deselectButtonColor;
    }

    public void OpenDieLayout()
    {
        _dieLayout.SetActive(true);
    }

    public void SelectButtonSound()
    {
        _audio.Play();
    }
}
