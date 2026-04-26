using UnityEngine;
public interface ICondition<T>
{
    bool Check(T context);
    bool Check(T context, Move move) => Check(context); // Default implementation for conditions that don't need the move
}

public class HasElement : ICondition<Battler>
{   
    readonly Battler.Elements element;

    public HasElement(Battler.Elements element)
    {
        this.element = element;
    }

    public bool Check(Battler battler)
    {
        bool result = battler.Type == element;
        Debug.Log($"[Condition] Checking if {battler.Name} has element {element}. Current type: {battler.Type}. Result: {result}");
        return result;
    }

}

public class IsParalyzed : ICondition<Battler>
{
    public bool Check(Battler battler)
    {
        // Check if the battler is paralyzed
        return false; // Placeholder
    }
}

public class And<T> : ICondition<T>
{
    readonly ICondition<T> left;
    readonly ICondition<T> right;

    public And(ICondition<T> left, ICondition<T> right)
    {
        this.left = left;
        this.right = right;
    }

    public bool Check(T context)
    {
        return left.Check(context) && right.Check(context);
    }
}

public class Or<T> : ICondition<T>
{
    readonly ICondition<T> left;
    readonly ICondition<T> right;

    public Or(ICondition<T> left, ICondition<T> right)
    {
        this.left = left;
        this.right = right;
    }

    public bool Check(T context)
    {
        return left.Check(context) || right.Check(context);
    }
}

public class Not<T> : ICondition<T>
{
    readonly ICondition<T> condition;

    public Not(ICondition<T> condition)
    {
        this.condition = condition;
    }

    public bool Check(T context)
    {
        return !condition.Check(context);
    }
}

public class Probability : ICondition<ActionContext>
{
    public bool Check(ActionContext actionContext)
    {
        int percentage = actionContext.CurrentMove.Accuracy;
        bool result = Random.Range(0, 100) < percentage;
        Debug.Log($"[Condition] Probability Check: {percentage}% chance, Result: {result}");
        return result;
    }
}

public class For : ICondition<ActionContext>
{
    private ITarget target;
    private ICondition<Battler> condition;

    public For(ITarget target, ICondition<Battler> condition)
    {
        this.target = target;
        this.condition = condition;
    }

    public bool Check(ActionContext actionContext)
    {
        var battler = target.Selector(actionContext);
        return condition.Check(battler);
    }
}