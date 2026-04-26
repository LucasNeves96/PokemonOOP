public class EffectDecorator : IEffect
{
    protected readonly IEffect _innerEffect;

    protected EffectDecorator(IEffect innerEffect)
    {
        _innerEffect = innerEffect;
    }

    public virtual void Apply(ActionContext actionContext)
    {
        _innerEffect.Apply(actionContext);
    }
}