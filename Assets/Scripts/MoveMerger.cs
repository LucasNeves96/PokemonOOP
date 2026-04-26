using UnityEngine;
using System.Collections.Generic;
public static class MoveMerger
{
    public static Move MergeCards(Card card1, Card card2)
    {
        if (card1.Move == null || card2.Move == null)
        {
            Debug.Log("One or both cards do not have moves to merge.");
            return null;
        }
        card1.Unselect();
        card2.Unselect();
        string mergedName = $"{card1.Move.Name}-{card2.Move.Name}";
        int mergedPower = (card1.Move.Power + card2.Move.Power);
        int mergedAccuracy = (card1.Move.Accuracy + card2.Move.Accuracy) / 2;
        int mergedPP = card1.Move.PP + card2.Move.PP;
        Battler.Elements mergedType = card1.Move.Type; // For simplicity, take the type of the first move

        // Create a new move with the merged attributes
        Move mergedMove = new Move(
            mergedName,
            mergedPower,
            mergedAccuracy, 
            mergedPP, 
            mergedType, 
            attempt: new Cascade(
                new List<IAttempt> {card1.Move.Attempt, card2.Move.Attempt }
                ) 
            );
        TurnManager.instance.spawnCard(mergedMove);
        return mergedMove;
    }
}