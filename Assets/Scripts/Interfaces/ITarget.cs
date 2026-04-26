using System;

public interface ITarget
{
    public Battler Selector(ActionContext actionContext);
}

public class AttackerTarget : ITarget
{
    public Battler Selector(ActionContext actionContext)
    {
        return actionContext.Battle.Attacker;
    }
}

public class DefenderTarget : ITarget
{
    public Battler Selector(ActionContext actionContext)
    {
        return actionContext.Battle.Defender;
    }
}
