using UnityEngine;

public class Effect
{
    //-1 - permanent
    protected int _durationTurns;
    protected float _durationTime;

    protected bool _battleFree;

    protected int _turnsPassed;
    protected float _timePassed;

    public Effect(int turns)
    {
        _durationTime = turns;
    }

    public Effect(int turns, float seconds)
    {
        _durationTime = turns;
        _durationTime = seconds;
        _battleFree = true;
    }

    public virtual void Apply(Character character)
    {

    }

    public virtual void Tick(Character character)
    {
        if (_battleFree && BattleManager.Instance.GetCurrentState() != BattleState.Exploration)
        {
            _timePassed += Time.deltaTime;
            if (_timePassed >= _durationTime)
            {
                character.RemoveEffect(this);
                RemoveEffect(character);
            }
        }
        else
        {
            if (_durationTurns < 0)
            {
                if (BattleManager.Instance.GetCurrentState() == BattleState.BattleEnded)
                {
                    character.RemoveEffect(this);
                    RemoveEffect(character);
                }
            }
            else
            {
                _turnsPassed++;
                if (_turnsPassed >= _durationTurns)
                {
                    character.RemoveEffect(this);
                    RemoveEffect(character);
                }
            }
        }
    }

    protected virtual void RemoveEffect(Character character)
    {

    }
}
