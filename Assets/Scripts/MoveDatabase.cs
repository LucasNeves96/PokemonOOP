using System.Collections.Generic;
using UnityEngine;
public class MoveDatabase
{   
    public static readonly Move Thunderbolt = new Move (
        name: "Thunderbolt",
        power: 90,
        accuracy: 90,
        pp: 10,
        type:Battler.Elements.Electric,
        attempt: new Attempt(
            animation_placeholder: "bleh",
            accuracyCheck: new Probability(),
            onHit: new FormulaDamage(new DefenderTarget())
        )
    );

    public static readonly Move TripleKick = new Move(
        name: "Triple Kick",
        power: 10,
        accuracy: 95,
        pp: 10,
        type: Battler.Elements.Fighting,
        attempt: new Cascade(
            new List<IAttempt> {
                new Attempt(
                    animation_placeholder: "bleh",
                    accuracyCheck: new Probability(),
                    onHit: new DirectDamage(3, new DefenderTarget())
                ),
                new Attempt(
                    animation_placeholder: "bleh",
                    accuracyCheck: new Probability(),
                    onHit: new DirectDamage(6, new DefenderTarget())
                ),
                new Attempt(
                    animation_placeholder: "bleh",
                    accuracyCheck: new Probability(),
                    onHit: new DirectDamage(9, new DefenderTarget())
                )
            }
        )
    );

    public static readonly Move ParalyzingShock = new Move (
        name: "Paralyzing Shock",
        power: 40,
        accuracy: 80,
        pp: 15,
        type: Battler.Elements.Electric,
        attempt: new Attempt(
            animation_placeholder: "bleh",
            accuracyCheck: new And<ActionContext>(
                new For(
                    new DefenderTarget(),
                    new Not<Battler>(new HasElement(Battler.Elements.Electric))
                ),
                new Probability()
            ),
            onHit: new FormulaDamage(new DefenderTarget())
        )
    );
}