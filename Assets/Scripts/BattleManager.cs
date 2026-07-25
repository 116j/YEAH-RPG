using Cysharp.Threading.Tasks;
using System.Linq;
using UnityEngine;

public enum BattleState
{
    Exploration,
    BattleStarted,
    PlayerTurn,
    EnemyTurn,
    WaitingPlayerActions,
    BattleEnded
}

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance { get; private set; }

    BattleState _currentState;
    int _roundNum = 1;
    bool _isPlayerFirst;

    Character _player;
    EnemyCharacter[] _enemies;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public BattleState GetCurrentState() => _currentState;

    public void TriggerBattle(bool onlyHostileEnemies, bool enemyAttack)
    {
        if(_currentState == BattleState.Exploration) {
            EnemyCharacter[] enemies = FindObjectsByType<EnemyCharacter>();
            if (enemies != null && enemies.Length > 0)
            {
                if (onlyHostileEnemies)
                {
                    StartBattle(enemyAttack, enemies.Where(enemy => enemy.Hostile && enemy.IsAlive).ToArray());
                }
                else
                {
                    StartBattle(enemyAttack, enemies.Where(enemy => enemy.Attackable&&enemy.IsAlive).ToArray());
                }
            }
        }
    }

    public void StartBattle(bool enemyAtack = false, params EnemyCharacter[] enemies)
    {
        if (_currentState == BattleState.Exploration)
        {
            _player = PlayerMovement.Instance.gameObject.GetComponent<Character>();
            _enemies = enemies;
            bool anyEnemyActive = false;
            for (int i = 0; i < _enemies.Length; i++)
            {
                if (enemies[i].IsAlive && enemies[i].Attackable)
                {
                    enemies[i].SetHostile(true);
                    anyEnemyActive = true;
                }
            }
            if (!anyEnemyActive)
                return;
            _isPlayerFirst = !enemyAtack;
            HUDManager.Instance.SetBattleState(BattleState.BattleStarted);
            PlayerCharacter.Instance.StopMovement();
            _currentState = _isPlayerFirst ? BattleState.PlayerTurn : BattleState.EnemyTurn;
            HUDManager.Instance.SetBattleState(_currentState);
            BackgroundMusicManager.Instance.StartBattleMusic();
            GameLog.Instance.AddLog($"ROUND {_roundNum}");
            Battle().Forget();
        }
    }

    async UniTaskVoid Battle()
    {
        bool anyEnemyActive = false;
        while (_currentState != BattleState.BattleEnded)
        {
            switch (_currentState)
            {
                case BattleState.EnemyTurn:
                    HUDManager.Instance.SetBattleState(_currentState);
                    PlayerInput.Instance.LockInput(true);
                    for (int i = 0; i < _enemies.Length; i++)
                    {
                        if (_enemies[i].IsAlive && _enemies[i].Hostile)
                        {
                            await _enemies[i].MakeTurn(_player);
                            anyEnemyActive = _enemies[i].IsAlive && _enemies[i].Hostile;
                        }
                    }
                    if (!anyEnemyActive)
                    {
                        EndBattle();
                        break;
                    }
                    if (_isPlayerFirst)
                    {
                        NextRound();
                    }
                    else
                    {
                        _currentState = BattleState.PlayerTurn;
                    }
                    break;
                case BattleState.PlayerTurn:
                    PlayerInput.Instance.LockInput(false);
                    _currentState = BattleState.WaitingPlayerActions;
                    break;
                case BattleState.WaitingPlayerActions:
                    for (int i = 0; i < _enemies.Length; i++)
                    {
                        if (_enemies[i].IsAlive && _enemies[i].Hostile)
                        {
                            anyEnemyActive = true;
                        }
                    }

                    if (!anyEnemyActive)
                    {
                        EndBattle();
                    }
                    break;

            }
            anyEnemyActive = false;
            HUDManager.Instance.SetBattleState(_currentState);
            await UniTask.Yield();
        }

        _currentState = BattleState.Exploration;

    }

    public void EndPlayersTurn()
    {
        if (_currentState == BattleState.WaitingPlayerActions)
        {

            if (!_isPlayerFirst)
            {
                NextRound();
            }
            else
            {
                _currentState = BattleState.EnemyTurn;
            }
        }
    }

    public void EndBattle()
    {
        if (_currentState != BattleState.Exploration)
        {
            _currentState = BattleState.BattleEnded;
            HUDManager.Instance.SetBattleState(_currentState);
            PlayerCharacter.Instance.ResetObjectCencel();
            PlayerCharacter.Instance.ResetObjectReroll();
            PlayerCharacter.Instance.ApplyEffects();
            BackgroundMusicManager.Instance.EndBattleMusic();
            for (int i = 0; i < _enemies.Length; i++)
            {
                _enemies[i].ApplyEffects();
                if (_enemies[i] is GatekeeperEnemy)
                {
                    _enemies[i].SetHostile(false);
                }
            }
            PlayerCharacter.Instance.HideTurn();
            PlayerInput.Instance.LockInput(false);
        }
    }

    void NextRound()
    {
        _roundNum++;
        GameLog.Instance.AddLog($"ROUND {_roundNum}");
        for (int i = 0; i < _enemies.Length; i++)
        {
            if (_enemies[i].IsAlive)
            {
                _enemies[i].RestorePointsAfterTurn();
            }
        }
        PlayerCharacter.Instance.ResetObjectCencel();
        _player.RestorePointsAfterTurn();
        _currentState = _isPlayerFirst ? BattleState.PlayerTurn : BattleState.EnemyTurn;
        PlayerCharacter.Instance.ApplyEffects();
        for (int i = 0; i < _enemies.Length; i++)
        {
            _enemies[i].ApplyEffects();
        }
        PlayerCharacter.Instance.HideTurn();
    }
}
