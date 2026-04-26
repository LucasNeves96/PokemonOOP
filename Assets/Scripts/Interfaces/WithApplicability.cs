class WithApplicability : MoveDecorator
{
    public WithApplicability(IMove inner) : base(inner) {}
    ICondition<Battle> condition;
    public override void Execute(Battle battle)
    {
        if (condition.Check(battle))
        {
            base.Execute(battle);
        }
    }
}