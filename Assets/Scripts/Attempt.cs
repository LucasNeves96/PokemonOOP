using UnityEngine;
using System.Collections.Generic;

public class Attempt : IAttempt
{
    public string animation_placeholder;

    //ICondition<Battle> animation;
    public IEffect onHit;
    public IEffect onMiss;
    public IEffect afterEffect;
    public ICondition<ActionContext> accuracyCheck;
    public Attempt(string animation_placeholder, ICondition<ActionContext> accuracyCheck, IEffect onHit, IEffect onMiss = null, IEffect afterEffect = null)
    {
        this.animation_placeholder = animation_placeholder;
        this.accuracyCheck = accuracyCheck;
        this.onHit = onHit;
        this.onMiss = onMiss;
        this.afterEffect = afterEffect;
    }

    void IAttempt.Execute(ActionContext actionContext)
    {
        if(accuracyCheck.Check(actionContext) == true)
        {
            onHit.Apply(actionContext);
        }
        else
        {
            if(onMiss != null)
            {
                onMiss.Apply(actionContext);
            }
        }
    }

    IEnumerable<IAttempt> IAttempt.GetSubAttempts()
    {
        return new List<IAttempt>() { this };
    }
}