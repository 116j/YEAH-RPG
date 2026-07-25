using UnityEngine;
using UnityEngine.Tilemaps;


public class PlayerMovement : Movement
{
    public static PlayerMovement Instance { get; private set; }

    readonly float _runSpeed = 5f;

    Vector3 _spawnPoint = new Vector3(0.165999994f, -3.69499993f, 0);

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    protected override void Start()
    {
        transform.position = _spawnPoint;
        base.Start();
        _character = GetComponent<PlayerCharacter>();
    }

    protected override void Update()
    {
        base.Update();

        if (PlayerInput.Instance.CancelAction)
        {
            if (PlayerCharacter.Instance.SkillSelected)
            {
                PopUpWindow.Instance.CloseMessage();
                PlayerCharacter.Instance.SkillSelected = false;
            }
        }
        if (BattleManager.Instance.GetCurrentState() == BattleState.Exploration)
        {
            if (_canMove && PlayerInput.Instance.Click)
            {
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(PlayerInput.Instance.MousePosition);
                GameObject enemy = MapNavigation.Instance.GetEnemy(mousePos);
                if (enemy != null)
                {
                    MoveToEnemy(enemy);

                }
                else if (MapNavigation.Instance.GetCellPosition(mousePos, out Tilemap tilemap, out int levelNum, out Vector3Int cellPos))
                {
                    StopMovement();
                    enemy = MapNavigation.Instance.GetEnemyOnCell(cellPos, levelNum);
                    if (enemy != null)
                    {
                        MoveToEnemy(enemy);
                    }
                    else if (!PlayerCharacter.Instance.SkillSelected)
                    {
                        MoveToTargetTile(mousePos, cellPos, levelNum, _movementCancel.Token, true).Forget();
                    }
                }
                _currentSpeed = _walkSpeed;
            }

            if (PlayerInput.Instance.DoubleClick)
            {
                _currentSpeed = _runSpeed;
            }
        }
        else if (_character.IsAlive && BattleManager.Instance.GetCurrentState() == BattleState.WaitingPlayerActions)
        {
            if (_canMove && _character.CanMove && !_isMoving && PlayerInput.Instance.Click)
            {
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(PlayerInput.Instance.MousePosition);
                _currentSpeed = _walkSpeed;

                GameObject enemy = MapNavigation.Instance.GetEnemy(mousePos);
                if (enemy != null && PlayerCharacter.Instance.CanGetToTarget(mousePos))
                {
                    MoveToEnemy(enemy);
                }
                else if (MapNavigation.Instance.GetCellPosition(mousePos, out Tilemap tilemap, out int levelNum, out Vector3Int cellPos) && PlayerCharacter.Instance.CanGetToCell(mousePos))
                {
                    StopMovement();
                    enemy = MapNavigation.Instance.GetEnemyOnCell(cellPos, levelNum);
                    if (enemy != null && PlayerCharacter.Instance.CanGetToTarget(mousePos))
                    {
                        MoveToEnemy(enemy);
                    }
                    else if (!PlayerCharacter.Instance.SkillSelected)
                    {
                        MoveToTargetTile(mousePos, cellPos, levelNum, _movementCancel.Token, true).Forget();
                    }
                }
            }
        }
    }

    async void MoveToEnemy(GameObject enemy)
    {
        if (PlayerCharacter.Instance.SkillSelected)
        {
            PopUpWindow.Instance.CloseMessage();
        }
        StopMovement();
        int levelNum = 0;
        Vector3Int targetCell = GetTargetCell(enemy.transform.position, ref levelNum);
        int cellsToEnemy = GetCellsCountToCell(targetCell, levelNum);
        bool battleStarted = BattleManager.Instance.GetCurrentState() != BattleState.Exploration;
        await MoveToTargetTileAsync(enemy.transform.position, targetCell, levelNum, _movementCancel.Token, true);
        MapHighlight.Instance.SetHover(enemy.transform.position, false);
        int newCellsToEnemy = GetCellsCountToCell(targetCell, levelNum);
        if (newCellsToEnemy != 0)
        {
            if (newCellsToEnemy > 0 && battleStarted)
                _character.BattleMove(cellsToEnemy - newCellsToEnemy);
            return;
        }
        if (cellsToEnemy > 0 && battleStarted)
        {
            _character.BattleMove(cellsToEnemy);
        }

        if (BattleManager.Instance.GetCurrentState() == BattleState.Exploration && !PlayerCharacter.Instance.SkillSelected)
        {
            PlayerCharacter.Instance.Target = enemy.GetComponent<EnemyCharacter>();
            if (!PlayerCharacter.Instance.Target.IsAlive)
            {
                PopUpWindow.Instance.PopUpMessage("Leave him alone, he's already dead", 3f);
                PlayerCharacter.Instance.Target = null;
                return;
            }
            PlayerCharacter.Instance.Target.Interact();
            PlayerCharacter.Instance.CanInteract = false;
            PlayerCharacter.Instance.Target = null;
        }
        else if (PlayerCharacter.Instance.SkillSelected)
        {
            PlayerCharacter.Instance.CanInteract = true;
            PlayerCharacter.Instance.Target = enemy.GetComponent<EnemyCharacter>();
            if (!PlayerCharacter.Instance.Target.IsAlive)
            {
                PopUpWindow.Instance.PopUpMessage("Leave him alone, he's already dead", 3f);
                PlayerCharacter.Instance.Target = null;
                PlayerCharacter.Instance.CanInteract = false;
            }
        }
    }
}
