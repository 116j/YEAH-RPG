using Cysharp.Threading.Tasks;
using System.Linq;
using System;
using UnityEngine;

public class EnemyCharacter : Character
{
    [SerializeField]
    protected bool _hostile;
    [SerializeField]
    protected bool _attackable;
    [SerializeField]
    protected Vector3 _messageOffset;

    public bool Hostile => _hostile;
    public bool Attackable => _attackable;

    BattleTrigger _battleTriggerZone;


    protected override void Start()
    {
        base.Start();
        _movement = GetComponent<EnemyMovement>();
        _battleTriggerZone = transform.GetChild(0).GetComponent<BattleTrigger>();
    }

    public async UniTask MakeTurn(Character target)
    {
        ApplyEffects();
        await UniTask.Delay(3000);
        EnemyMessage.Instance.Close();
        if (target.IsHiding)
        {
            GameLog.Instance.AddLog($"{_characterName} can't find his enemy.\r\n");
            return;
        }
        if (_stunned)
        {
            GameLog.Instance.AddLog($"{_characterName} stunned in this turn.\r\n");
            await UniTask.Yield();
            return;
        }
        await UniTask.WaitUntil(()=>!target.IsMoving);
        int levelNum = 0;
        Vector3Int targetCellPos = _movement.GetTargetCell(target.transform.position, ref levelNum);
        int cellsToPlayer = _movement.GetCellsCountToCell(targetCellPos, levelNum);
        if (cellsToPlayer > 0 && CanMove)
        {
            await Pusuit(cellsToPlayer, targetCellPos, levelNum);
        }

        cellsToPlayer = _movement.GetCellsCountToCell(targetCellPos, levelNum);
        while (cellsToPlayer == 0 && _currentActionPoints > 1 && target.IsAlive &&IsAlive)
        {
            if (_currentHitPoints <= _hitPoints / 3 && HasSkill(typeof(NegociationSkill)) && UnityEngine.Random.value > 0.65f)
            {
                await ApplySkill(GetSkill(typeof(NegociationSkill)));
            }
            else
            {
                await Attack(target);
            }
            await UniTask.Delay(2000);
        }
    }

    public async UniTask Pusuit(int cellsToTarget, Vector3Int targetCell, int levelNum)
    {
        if (!_canMove)
        {
            GameLog.Instance.AddLog($"{_characterName} can't move in this turn.\r\n");
            return;
        }

        if (cellsToTarget > (_currentActionPoints * _moveCost))
        {
            if (HasSkill(typeof(NigerundaySkill)))
            {
                CharacterSkill skill = GetSkill(typeof(NigerundaySkill));
                await ApplySkill(skill);
            }
        }
        Vector3 closestCellPos = (_movement as EnemyMovement).GetClosestCell(targetCell,levelNum, _currentActionPoints * _moveCost);
        await _movement.MoveToTargetCell(targetCell, levelNum);
        BattleMove(cellsToTarget);
    }

    public async UniTask Attack(Character target)
    {
        float sum = 0f;
        CharacterSkill[] attackSkills = _skills.Where(s => s is AttackSkill).ToArray();
        float value = UnityEngine.Random.Range(0, attackSkills.Sum(s => GetSkillSucessProbability(s)));
        for (int i = 0; i < attackSkills.Length; i++)
        {
            sum += GetSkillSucessProbability(attackSkills[i]);
            if (value < sum)
            {
               await ApplySkill(attackSkills[i], target);
                return;
            }
        }
       await ApplySkill(attackSkills[attackSkills.Length - 1], target);
    }

    protected bool HasSkill(Type skillType)
    {
        return _skills.Any(s => skillType.IsInstanceOfType(s));
    }

    protected CharacterSkill GetSkill(Type skillType)
    {
        return _skills.FirstOrDefault(s => skillType.IsInstanceOfType(s));
    }

    public virtual void SetHostile(bool hostile)
    {
        _hostile = _attackable && hostile;
        _battleTriggerZone.SetActive(_attackable && hostile);
    }

    public virtual void SetAttackable(bool attackable)
    {
        _attackable = attackable;
    }

    public virtual void ApplliedSkill(Type skillType, RollResult skillResult)
    {

    }

    public virtual void Interact()
    {

    }
}
