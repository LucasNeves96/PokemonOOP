class Faint : IEffect
{
    Battler target;
    public Faint(Battler target)
    {
        this.target = target;
    }
    public void Apply(ActionContext actionContext)
    {
        // Code to make the Pokemon faint
    }
}