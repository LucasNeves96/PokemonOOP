public abstract class MoveDecorator : IMove
{
    protected readonly IMove _innerMove;

    protected MoveDecorator(IMove innerMove)
    {
        _innerMove = innerMove;
    }

    public virtual void Execute(Battle battle)
    {
        _innerMove.Execute(battle);
    }
}