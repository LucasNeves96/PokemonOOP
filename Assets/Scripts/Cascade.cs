using System.Collections.Generic;

class Cascade : IAttempt
{
    List<IAttempt> attempts;

    public Cascade(List<IAttempt> attempts)
    {
        this.attempts = attempts;
    }
    void IAttempt.Execute(ActionContext actionContext)
    {
        attempts.ForEach(attempt => attempt.Execute(actionContext));
    }
}