using System.Collections.Generic;

public interface IAttempt
{
    void Execute(ActionContext actionContext);
    IEnumerable<IAttempt> GetSubAttempts();
}