using System;
using UnityEngine;
public class Move : IMove
{
    public string Name;
    public int Power;
    public int Accuracy;
    public int PP;
    public Battler.Elements Type;
    public IAttempt Attempt;

    public Move(string name, int power, int accuracy, int pp, Battler.Elements type, IAttempt attempt)
    {
        Name = name;
        Power = power;
        Accuracy = accuracy;
        PP = pp;
        Type = type;
        Attempt = attempt;
    }

    public Move(Move other)
    {
        Name = other.Name;
        Power = other.Power;
        Accuracy = other.Accuracy;
        PP = other.PP;
        Type = other.Type;
        Attempt = other.Attempt;
    }

    public void Execute(Battle battle)
    {
        if (PP <= 0)
        {
            Debug.Log($"{Name} has no PP left!");
            return;
        }

        PP--;
        Debug.Log($"{Name} used! Remaining PP: {PP}");
        Attempt.Execute(new ActionContext(battle, this));
        battle.Attacker.UpdateText();
        battle.Defender.UpdateText();
    }
}
