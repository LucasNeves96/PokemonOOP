using System.Collections.Generic;

public class Combo : IAttempt
{
    //private string animation_placeholder;

    ICondition<ActionContext> accuracy;
    IEffect every;
    INumber hits;

    void IAttempt.Execute(ActionContext actionContext)
    {
        
    }

    IEnumerable<IAttempt> IAttempt.GetSubAttempts()
    {
        return new List<IAttempt>();
    }
}