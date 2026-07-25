using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI _currentHPText;
    [SerializeField]
    TextMeshProUGUI _currentAPText;
    [SerializeField]
    TextMeshProUGUI _currentStateText;
    [SerializeField]
    TextMeshProUGUI _characterNameText;
    [SerializeField]
    GameObject _endTurnButton;
    [SerializeField]
    TextMeshProUGUI _turnObj;
    [SerializeField]
    Image _battleModeButton;

    public static HUDManager Instance { get; private set; }


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void SetBattleState(BattleState state)
    {
        switch (state)
        {
            case BattleState.BattleStarted:
                PopUpWindow.Instance.CloseMessage();
                PopUpWindow.Instance.PopUpMessage("Battle started", 3f);
                _turnObj.transform.parent.gameObject.SetActive(true);
                _endTurnButton.SetActive(true);
                UIManager.Instance.SelectButton(_battleModeButton);
                break;
            case BattleState.PlayerTurn:
                _turnObj.text = "Player's turn";
                break;
            case BattleState.EnemyTurn:
                _turnObj.text = "Enemy's turn";
                break;
            case BattleState.BattleEnded:
                PopUpWindow.Instance.CloseMessage();
                PopUpWindow.Instance.PopUpMessage("Battle ended", 3f);
                _turnObj.transform.parent.gameObject.SetActive(false);
                _endTurnButton.SetActive(false);
                UIManager.Instance.DeselectButton(_battleModeButton);
                break;
        }
    }

    public void StartBattleMode()
    {
        BattleManager.Instance.TriggerBattle(false, false);
    }

    public void SetCharacterName(string name)
    {
        _characterNameText.text = name;
    }

    public void SetCurrentState(string state)
    {
        _currentStateText.text = state;
    }

    public void SetCurrentHP(int hp, int allHP)
    {
        _currentHPText.text = $"HP: {hp}/{allHP}";
    }

    public void SetCurrentAP(int ap, int allAP)
    {
        _currentAPText.text = $"AP: {ap}/{allAP}";
    }

    public void CancelAction()
    {
        if (PlayerCharacter.Instance.SkillSelected)
        {
            PopUpWindow.Instance.CloseMessage();
            PlayerCharacter.Instance.SkillSelected = false;
        }
    }
}
