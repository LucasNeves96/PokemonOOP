class OHKO : IEffect
{
    Battler target;

    public OHKO(Battler target)
    {
        this.target = target;
    }
    public void Apply(ActionContext actionContext)
    {
        target.Hp = 0;
    }
}