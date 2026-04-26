using System.Collections.Generic;

class Sequence : EffectDecorator
{
    readonly List<IEffect> _effects;
    public Sequence(IEffect innerEffect, List<IEffect> effects) : base(innerEffect)
    {
        _effects = effects;
    }
}