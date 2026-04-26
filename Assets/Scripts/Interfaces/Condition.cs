public class Condition : EffectDecorator
{
    readonly string _conditionName;
    public Condition(IEffect innerEffect, string conditionName) : base(innerEffect)
    {
        _conditionName = conditionName;
    }

    IEffect OnPass;
    IEffect OnFail;
    ICondition<Battle> Check;

}