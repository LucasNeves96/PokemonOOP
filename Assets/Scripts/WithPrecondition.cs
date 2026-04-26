class WithPrecondition : MoveDecorator
{
    readonly ICondition<Battler> condition;
    public enum BattlerSelector { Attacker, Defender };
    readonly BattlerSelector battlerSelector;


    public WithPrecondition(IMove inner, ICondition<Battler> condition, BattlerSelector battler) : base(inner)
    {
        this.condition = condition;
        this.battlerSelector = battler;
    }

    public override void Execute(Battle battle)
    {
        var target = battlerSelector == BattlerSelector.Attacker ? battle.Attacker : battle.Defender;
        if (condition.Check(target))
        {
            base.Execute(battle);
        }
    }
}