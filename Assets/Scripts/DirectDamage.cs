using UnityEngine;

class DirectDamage : IEffect
{
    readonly int _damage;
    readonly ITarget _target;
    public DirectDamage(int damage, ITarget target)
    {
        _damage = damage;
        _target = target;
    }

    public void Apply(ActionContext actionContext)
    {
        Debug.Log($"Applying DirectDamage: {_damage} damage to {_target.Selector(actionContext).Name}");
        _target.Selector(actionContext).Hp -= _damage;
    }
}