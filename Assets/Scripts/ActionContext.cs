public class ActionContext
{
    public readonly Battle Battle;
    public readonly Move CurrentMove;

    public ActionContext(Battle battle, Move currentMove)
    {
        Battle = battle;
        CurrentMove = currentMove;
    }
}