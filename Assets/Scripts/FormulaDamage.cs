using UnityEngine;
class FormulaDamage : IEffect
{
    int damage;
    ITarget target;
    int multiplier;
    public FormulaDamage(ITarget target, int mult = 1)
    {
        this.target = target;
        multiplier = mult;
    }

    public void Apply(ActionContext actionContext)
    {
        damage = actionContext.CurrentMove.Power*multiplier/10;
        target.Selector(actionContext).Hp -= damage;
        Debug.Log($"Applying FormulaDamage: {damage} damage to {target.Selector(actionContext).Name}");
    }
}