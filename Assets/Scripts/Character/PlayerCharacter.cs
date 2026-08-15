using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerCharacter : Character
{
    public static PlayerCharacter Instance { get; private set; }

    public bool SkillSelected { get; set; }
    public bool CanInteract { get; set; }
    public EnemyCharacter Target { get; set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    protected override void Start()
    {
        base.Start();
        HUDManager.Instance.SetCharacterName(_characterName);
        HUDManager.Instance.SetCurrentState("Normal");
        HUDManager.Instance.SetCurrentAP(_currentActionPoints, _actionPoints);
        HUDManager.Instance.SetCurrentHP(_currentHitPoints, _hitPoints);
        _movement = GetComponent<PlayerMovement>();
    }

    public override void ChangeActionPoints(int points)
    {
        base.ChangeActionPoints(points);
        HUDManager.Instance.SetCurrentAP(_currentActionPoints, _actionPoints);
    }

    public override void ChangeHitPoints(int points)
    {
        base.ChangeHitPoints(points);
        HUDManager.Instance.SetCurrentHP(_currentHitPoints, _hitPoints);
    }

    public string GetAPToEnemy(Vector3 mousePos)
    {
        if (_stunned)
        {
            return "You stunned and can't move";
        }
        else if(!_canMove)
        {
            return "Can't move this turn";
        }
        int levelNum = 0;
        Vector3Int targetPos = _movement.GetTargetCell(mousePos, ref levelNum);
        int cellsToEnemy = _movement.GetCellsCountToCell(targetPos, levelNum);
        if (cellsToEnemy > _currentActionPoints * _moveCost)
        {
            return "You don't have enough AP";
        }
        else
        {
            return $"-{cellsToEnemy / _moveCost} AP";
        }
    }

    public string GetAPToCell(Vector3Int cellPos, int levelNum)
    {
        if (_stunned)
        {
            return "You stunned and can't move";
        }
        else if (!_canMove)
        {
            return "Can't move this turn";
        }

        int cellsToCell = _movement.GetCellsCountToCell(cellPos, levelNum);
        if (cellsToCell > _currentActionPoints * _moveCost)
        {
            return "You don't have enough AP";
        }
        else
        {
            return $"-{cellsToCell / _moveCost} AP";
        }
    }

    public bool CanGetToTarget(Vector3 targetPos)
    {
        int levelNum = 0;
        Vector3Int targetCell = _movement.GetTargetCell(targetPos, ref levelNum);
        int cellsToTarget = _movement.GetCellsCountToCell(targetCell, levelNum);
        return CanMove && cellsToTarget >= 0 && cellsToTarget <= _currentActionPoints * _moveCost;
    }
    public bool CanGetToCell(Vector3 cellPos)
    {
        int cellsToCell = _movement.GetCellsCountToCellPosition(cellPos);
        return CanMove && cellsToCell >= 0 && cellsToCell <= _currentActionPoints * _moveCost;
    }

    public async UniTaskVoid SetSkill(CharacterSkill skill)
    {
        if (IsAlive && !_stunned && (BattleManager.Instance.GetCurrentState() == BattleState.Exploration ||
            BattleManager.Instance.GetCurrentState() == BattleState.WaitingPlayerActions))
        {
            if (_currentActionPoints >= skill.Cost)
            {
                if (skill.requireEnemy)
                {
                    SkillSelected = true;
                    PopUpWindow.Instance.PopUpMessage("Choose a target\r\nPress RMB to cancel", -1);
                    await UniTask.WaitUntil(() => CanInteract || !SkillSelected);
                    if (SkillSelected)
                    {
                        if (skill is AttackSkill && !Target.Attackable)
                        {
                            GameLog.Instance.AddLog("You can't attack this target.\r\n");
                        }
                        else
                        {
                            await ApplySkill(skill, Target);
                        }
                        Target = null;
                        CanInteract = false;
                        SkillSelected = false;
                        PopUpWindow.Instance.CloseMessage();
                    }
                }
                else
                {
                    await ApplySkill(skill);
                }
                await UniTask.Yield();
            }
            else
            {
                PopUpWindow.Instance.PopUpMessage("You don't have enough AP", 3f);
            }
        }
        else if (_stunned)
        {
            PopUpWindow.Instance.PopUpMessage("You stunned and can't take any actions", 3f);
        }
    }

    public override void Hide(int turns, float time)
    {
        base.Hide(turns, time);
        HUDManager.Instance.SetCurrentState("Hiding");
    }

    public override void HideTurn()
    {
        base.HideTurn();
        if (!_isHiding)
        {
            HUDManager.Instance.SetCurrentState("Normal");
        }
    }

    public override void SetStun(bool stunned)
    {
        base.SetStun(stunned);
        HUDManager.Instance.SetCurrentState(stunned ? "Stunned" : "Normal");
    }

    public override string Damage(int damage, bool attack = false)
    {
        string log = base.Damage(damage, attack);
        if (!IsAlive)
        {
            UIManager.Instance.OpenDieLayout();
            PlayerInput.Instance.LockInput(true);
        }

        return log;
    }

    public override void StopHiding()
    {
        base.StopHiding();
        HUDManager.Instance.SetCurrentState("Normal");
    }

    public override async UniTask Objection(string objection, Character character, CharacterSkill skill, Character enemy = null)
    {
        UIManager.Instance.ObjectionWindow(true, objection);
        PlayerInput.Instance.LockInput(true);
        await UniTask.WaitUntil(() => !UIManager.Instance.ObjectionOpened() || ObjectionMade);
        if (ObjectionMade)
        {
            if (_objectReroll)
            {
                GameLog.Instance.AddLog($"{character.ToString()} rerolls for {skill.name}.\r\n");
                await character.ApplySkill(skill, enemy);
            }
            else
            {
                GameLog.Instance.AddLog($"{character.ToString()} cancels it's {skill.name} roll result.\r\n");
                if (character is EnemyCharacter)
                {
                    character.ChangeActionPoints(skill.Cost);
                }
            }
            UIManager.Instance.ObjectionWindow(false);
        }
        PlayerInput.Instance.LockInput(false);
    }

    public void ChooseReroll()
    {
        if (_canReroll)
        {
            _objectReroll = true;
            _canReroll = false;
        }
    }

    public void ChooseCancel()
    {
        if (_canCancel)
        {
            _objectCancel = true;
            _canCancel = false;
        }
    }

    public override void BattleMove(int cellCounts)
    {
        base.BattleMove(cellCounts);
        if (BattleManager.Instance.GetCurrentState() != BattleState.Exploration)
        {
            HUDManager.Instance.SetCurrentAP(_currentActionPoints, _actionPoints);
        }
    }

    public void StopMovement()
    {
        _movement.StopMovement();
    }
}
