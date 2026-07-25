using UnityEngine;

public class ReduceAttributeEffect : Effect
{
    Attribute _effectedAttribute;

    int _attributeModifier;

    public ReduceAttributeEffect(int turns, float seconds, Attribute attribute, int modifier) : base(turns, seconds)
    {
        _effectedAttribute = attribute;
        _attributeModifier = modifier;
    }

    public ReduceAttributeEffect(int turns, Attribute attribute, int modifier) : base(turns)
    {
        _effectedAttribute = attribute;
        _attributeModifier = modifier;
    }

    public override void Apply(Character character)
    {
        character.SetAttributeModifier(_effectedAttribute, _attributeModifier);
    }

    protected override void RemoveEffect(Character character)
    {
        character.SetAttributeModifier(_effectedAttribute, 1);
    }
}
