using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

public enum Attribute
{
    None,
    Strengh,
    Dexterity,
    Intelligence,
    Health,
    HitPoints,
    ActionPoints
}


public enum RollResult
{
    Fumble,
    Failure,
    Success,
    Critical
}

public class Character : MonoBehaviour
{
    [SerializeField]
    protected string _characterName;

    [Header("Attributes")]
    [SerializeField]
    protected int _strengh;
    [SerializeField]
    protected int _dexterity;
    [SerializeField]
    protected int _intelligence;
    [SerializeField]
    protected int _health;
    [SerializeField]
    protected int _hitPoints;
    [SerializeField]
    protected int _actionPoints;

    [SerializeField]
    protected CharacterSkill[] _skills;

    [SerializeField]
    protected CharacterTrait[] _traits;

    protected List<Effect> _effects = new List<Effect>();

    protected float[] _attributeModifiers = new float[7];

    public CharacterSkill[] Skills => _skills;
    public CharacterTrait[] Traits => _traits;
    public bool IsAlive => _currentHitPoints > 0;
    public int CurrentHP => _currentHitPoints;
    public bool IsHiding => _isHiding;
    public bool IsMoving => _movement.IsMoving;
    public bool CanObject => _canObject && (_canCancel || _canReroll);
    public bool ObjectionMade => _canObject && (_objectReroll || _objectCancel);
    public bool FoulBreath { get; private set; }
    public bool CanMove => IsAlive && !_stunned && _canMove && _currentActionPoints > 0;

    protected Movement _movement;
    protected Animator _animator;
    protected SFXManager _SFX;

    protected int _currentActionPoints;
    protected int _currentHitPoints;
    protected int _moveCost = 1;
    protected int _pointModifier;
    protected int _reactionAdditional;

    protected float _hideDuration;
    protected int _hideTurns;
    protected int _hideTurnsLeft;
    protected float _hideTimeLeft;

    protected bool _stunned;
    protected bool _canMove = true;
    protected bool _isHiding;
    protected bool _parry;
    protected bool _canObject;
    protected bool _canCancel;
    protected bool _canReroll;
    protected bool _objectReroll;
    protected bool _objectCancel;
    protected bool _honesty;

    protected Dictionary<Character, int> _negociationTargets = new Dictionary<Character, int>();
    protected Dictionary<Character, int> _charactersReputation = new Dictionary<Character, int>();

    readonly float _explorationPointsRestoreTime = 10f;
    float _explorationPointsRestoreTimer;

    protected virtual void Start()
    {
        _currentHitPoints = _hitPoints;
        _currentActionPoints = _actionPoints;

        for (int i = 0; i < _attributeModifiers.Length; i++)
        {
            _attributeModifiers[i] = 1;
        }

        foreach (var trait in _traits)
        {
            if (trait is SpecialTrait)
            {
                (trait as SpecialTrait).ApplyTrait(this);
            }
        }

        _movement = GetComponent<Movement>();
        _animator = GetComponent<Animator>();
        _SFX = GetComponent<SFXManager>();
    }


    protected void Update()
    {
        if ((BattleManager.Instance.GetCurrentState() == BattleState.Exploration)&&IsAlive)
        {
            ApplyEffects();
            _explorationPointsRestoreTimer += Time.deltaTime;
            if (_explorationPointsRestoreTimer >= _explorationPointsRestoreTime)
            {
                ChangeActionPoints(1);
                ChangeHitPoints(1);
            }
        }

        if (_isHiding)
        {
            _hideTimeLeft += Time.deltaTime;
            if (_hideTimeLeft >= _hideDuration && BattleManager.Instance.GetCurrentState() == BattleState.Exploration)
            {
                StopHiding();
            }
        }
    }

    public virtual void ChangeActionPoints(int points)
    {
        _currentActionPoints = Mathf.Clamp(_currentActionPoints + points, 0, GetAttribute(Attribute.ActionPoints));
    }

    public virtual void ChangeHitPoints(int points)
    {
        _currentHitPoints = Mathf.Clamp(_currentHitPoints + points, 0, GetAttribute(Attribute.HitPoints));
    }

    public async virtual UniTask Objection(string objection, Character character, CharacterSkill skill, Character enemy = null)
    {

    }

    public async UniTask ApplySkill(CharacterSkill skill, Character enemy = null)
    {
        if (skill.requireEnemy && _isHiding)
        {
            StopHiding();
        }
        if (BattleManager.Instance.GetCurrentState() == BattleState.Exploration && skill is AttackSkill)
        {
            BattleManager.Instance.StartBattle(false, enemy as EnemyCharacter);
        }
        Attribute skillAttribute = skill.GetTargetAttribute();
        RollResult attributeRoll;

        if (skill is NegociationSkill)
        {
            if (_negociationTargets.ContainsKey(enemy) && Mathf.Abs(_negociationTargets[enemy]) > 10)
            {
                attributeRoll = Roll(GetAttribute(skillAttribute) - (_honesty ? 4 : 0) + (_negociationTargets[enemy] - (int)Mathf.Sign(_negociationTargets[enemy]) * 10));
            }
            else
            {
                attributeRoll = Roll(GetAttribute(skillAttribute) - (_honesty ? 4 : 0) + (_negociationTargets.ContainsKey(enemy) ? _negociationTargets[enemy] : 0));
                SetCharismaBonus(0, enemy);
            }
        }
        else
        {
            attributeRoll = MakeRoll(skillAttribute);
        }
        ChangeActionPoints(-skill.Cost);
        string skillLog = $"{_characterName} uses {skill.skillName}.\r\n";
        if (!PlayerCharacter.Instance.ObjectionMade && PlayerCharacter.Instance.CanObject
            && (this is PlayerCharacter && attributeRoll == RollResult.Failure || this is EnemyCharacter && attributeRoll == RollResult.Success))
        {
            if (this is PlayerCharacter)
            {
                await PlayerCharacter.Instance.Objection("Object your Failure Roll!", this, skill, enemy);
            }
            else if (this is EnemyCharacter)
            {
                await PlayerCharacter.Instance.Objection("Object enemy's Success Roll!", this, skill, enemy);
            }
            if (PlayerCharacter.Instance.ObjectionMade)
            {
                PlayerCharacter.Instance.ResetObjection();
                return;
            }
        }

        skillLog += attributeRoll switch
        {
            RollResult.Success => skill.Success(this, enemy),
            RollResult.Failure => skill.Failure(this, enemy),
            RollResult.Critical => skill.Critical(this, enemy),
            RollResult.Fumble => skill.Fumble(this, enemy),
            _ => ""
        };

        GameLog.Instance.AddLog(skillLog);
    }

    public virtual void BattleMove(int cellCounts)
    {
        if (BattleManager.Instance.GetCurrentState() != BattleState.Exploration && _canMove && !_stunned)
        {
            _currentActionPoints -= cellCounts / _moveCost;
            GameLog.Instance.AddLog($"{_characterName} moves {cellCounts} cells for {cellCounts / _moveCost} AP.\r\n");
        }
    }

    public void RestorePointsAfterTurn()
    {
        if (IsAlive)
        {
            ChangeHitPoints(1 + Mathf.CeilToInt(_health / 5));
            ChangeActionPoints(GetAttribute(Attribute.ActionPoints));
        }
    }

    public void ChangeMoveCost(float modifier)
    {
        _moveCost = Mathf.CeilToInt(_moveCost * 1f * modifier);
    }

    public virtual string Damage(int damage, bool attack = false)
    {
        string log = "";
        if (attack && _parry)
        {
            RollResult parryResult = Roll((_strengh + _dexterity) / 2);
            if (parryResult >= RollResult.Success)
            {
                return $"{_characterName} parrys the attack and takes no damage.";
            }
        }
        ChangeHitPoints(-damage);
        log += $"{_characterName} loses {damage} HP.";

        if (!IsAlive)
        {
            _animator.speed = 0f;
            log += $"\r\n{_characterName} dies.";
        }

        return log;
    }

    public void AddEffect(Effect effect)
    {
        _effects.Add(effect);
        effect.Apply(this);
    }

    public void RemoveEffect(Effect effect)
    {
        _effects.Remove(effect);
    }

    public void ApplyEffects()
    {
        for (int i = 0; i < _effects.Count; i++)
        {
            _effects[i].Tick(this);
        }

        if (_canObject)
        {
            _canCancel = true;
        }
    }

    public void SetCharismaBonus(int charismaBonus, Character target)
    {
        if (!_charactersReputation.ContainsKey(target))
        {
            _charactersReputation[target] = 0;
        }
        if (charismaBonus == 0)
        {
            _negociationTargets.Remove(target);
        }
        else
        {
            _negociationTargets[target] = charismaBonus;
            _charactersReputation[target] += charismaBonus > 0 ? 1 : -1;
        }
    }

    public int GetCharacterReputation(Character character)
    {
        return _charactersReputation.ContainsKey(character) ? _charactersReputation[character] : 0;
    }

    public int GetAttribute(Attribute attribute)
    {
        switch (attribute)
        {
            case Attribute.Strengh:
                return Mathf.FloorToInt((_strengh + GetAttributeTraits(attribute)) * _attributeModifiers[(int)attribute]);
            case Attribute.Health:
                return Mathf.FloorToInt((_health + GetAttributeTraits(attribute) * _attributeModifiers[(int)attribute]));
            case Attribute.Dexterity:
                return Mathf.FloorToInt((_dexterity + GetAttributeTraits(attribute)) * _attributeModifiers[(int)attribute]);
            case Attribute.Intelligence:
                return Mathf.FloorToInt((_intelligence + GetAttributeTraits(attribute)) * _attributeModifiers[(int)attribute]);
            case Attribute.HitPoints:
                return Mathf.FloorToInt((_hitPoints + GetAttributeTraits(attribute)) * _attributeModifiers[(int)attribute]);
            case Attribute.ActionPoints:
                return Mathf.FloorToInt((_actionPoints + GetAttributeTraits(attribute)) * _attributeModifiers[(int)attribute]);
        }

        return 0;
    }

    public float GetAttributeTraits(Attribute attribute)
    {
        float total = 0;
        foreach (var trait in _traits)
        {
            if (trait.bonusAttribute == attribute)
            {
                total += trait.bonus;
            }

            if (trait.malusAttribute == attribute)
            {
                total += trait.malus;
            }
        }

        return total;
    }

    public virtual void SetStun(bool stunned)
    {
        _stunned = stunned;
    }

    public void SetAttributeModifier(Attribute attribute, int modifier)
    {
        _attributeModifiers[(int)attribute] = modifier;
    }

    public void SetParry(bool parry)
    {
        _parry = parry;
    }

    public void SetHonesty()
    {
        _honesty = true;
    }

    public void SetMove(bool canMove)
    {
        _movement.SetMove(canMove);
        _canMove = canMove;
    }

    public void AddObjection()
    {
        _canObject = true;
        _canReroll = true;
        _canCancel = true;
    }

    public void AddFoulBreath()
    {
        FoulBreath = true;
    }

    public void ResetObjectCencel()
    {
        _canCancel = true;
    }

    public void ResetObjectReroll()
    {
        _canReroll = true;
    }


    public void ResetObjection()
    {
        _objectCancel = _objectReroll = false;
    }

    public virtual void Hide(int turns, float time)
    {
        if (!_isHiding)
        {
            GameLog.Instance.AddLog(_characterName + " starts hiding.\r\n");
        }
        _isHiding = true;
        _hideDuration = time;
        _hideTurns = turns;
        _hideTimeLeft = 0f;
        _hideTurnsLeft = 0;
    }

    public virtual void HideTurn()
    {
        if (_isHiding)
        {
            _hideTurnsLeft++;
            if (_hideTurnsLeft >= _hideTurns)
            {
                StopHiding();
            }
        }
    }

    public virtual void StopHiding()
    {
        _isHiding = false;
        GameLog.Instance.AddLog(_characterName + " ends hiding.\r\n");
    }

    public RollResult MakeRoll(Attribute attribute)
    {
        return Roll(GetAttribute(attribute));
    }

    public RollResult MakeReactionRoll(Attribute attribute)
    {
        return Roll(GetAttribute(attribute) + attribute == Attribute.Intelligence ? _reactionAdditional : 0);
    }

    public void ChangeReactionAdditional(int change)
    {
        _reactionAdditional += change;
    }

    RollResult Roll(int attributeValue)
    {
        int diceRoll1 = Random.Range(1, 7);
        int diceRoll2 = Random.Range(1, 7);
        int diceRoll3 = Random.Range(1, 7);
        int rollResult = diceRoll1 + diceRoll2 + diceRoll3;

        if (rollResult >= 17)
        {
            return RollResult.Fumble;
        }
        else if (rollResult > attributeValue)
        {
            return RollResult.Failure;
        }
        else if (rollResult <= 4)
        {
            return RollResult.Critical;
        }
        else
        {
            return RollResult.Success;
        }
    }

    public string GetCharacterSkillsInfo()
    {
        string info = "";
        foreach (var skill in _skills)
        {
            int attributeResult = Mathf.Clamp(GetAttribute(skill.targetAttribute), 0, 18);
            info += $"{skill.skillName} | Threshold {attributeResult}/18 | {(GetSkillSucessProbability(skill)).ToString("F2")}% Chances\r\n\n";
        }

        return info;
    }

    public string GetCharacterTraitsInfo()
    {
        string info = "";
        foreach (var trait in _traits)
        {
            info += $"{trait.traitName}\r\n";
        }

        return info;
    }

    public string GetCharacterAttributesInfo()
    {
        string info = "";
        info += $"ST: {_strengh}\r\n";
        info += $"IQ: {_intelligence}\r\n";
        info += $"DX: {_dexterity}\r\n";
        info += $"HT: {_health}\r\n";
        info += "---\r\n";
        info += $"HP: {_currentHitPoints}/{_hitPoints}\r\n";
        info += $"AP: {_currentActionPoints}/{_actionPoints}\r\n";

        return info;
    }

    public float GetSkillSucessProbability(CharacterSkill skill)
    {
        return Mathf.Clamp(GetAttribute(skill.targetAttribute), 0, 18) / 18f * 100f;
    }

    public string GetAttributeName(Attribute attribute)
    {
        switch (attribute)
        {
            case Attribute.Strengh:
                return "ST";
            case Attribute.Health:
                return "HT";
            case Attribute.Dexterity:
                return "DX";
            case Attribute.Intelligence:
                return "IQ";
            case Attribute.HitPoints:
                return "HP";
            case Attribute.ActionPoints:
                return "AP";
        }

        return "";
    }

    public override string ToString()
    {
        return _characterName;
    }

    public void PlayFootstep()
    {
        _SFX.PlaySound("Footstep " + Random.Range(1, 3));
    }

    public void PlaySkillSound(string skillSFXName)
    {
        _SFX.PlaySound(skillSFXName);
    }
}
