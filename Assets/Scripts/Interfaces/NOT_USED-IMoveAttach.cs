public interface IMoveAttach<T>
{
    public IMove Attach(Move move, T attachment);
}

public class ConditionAttach : IMoveAttach<Condition>
{
    public IMove Attach(Move move, Condition obj)
    {
        return new Move(
            name: move.Name,
            power: move.Power,
            accuracy: move.Accuracy,
            pp: move.PP,
            type: move.Type,
            new Attempt("test",
                new Probability(),
                onHit: new DirectDamage(9, new AttackerTarget())
            )
        ); // do stuff
    }
}