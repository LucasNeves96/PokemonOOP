using System.Collections.Generic;

class Cascade : IAttempt
{
    public readonly List<IAttempt> attempts;

    public Cascade(List<IAttempt> attempts)
    {
        this.attempts = attempts;
    }
    void IAttempt.Execute(ActionContext actionContext)
    {
        attempts.ForEach(attempt => attempt.Execute(actionContext));
    }

    IEnumerable<IAttempt> IAttempt.GetSubAttempts()
    {
        foreach(var attempt in attempts)
        {
            yield return attempt;
            foreach(var sub in attempt.GetSubAttempts())
            {
                yield return sub;
            }
        }
    }
}