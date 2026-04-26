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
        IAttempt attempt1 = card1.Move.Attempt;
        IAttempt attempt2 = card2.Move.Attempt;
        // Create a new move with the merged attributes
        if(attempt1 is Cascade cascade1 && attempt2 is Cascade cascade2)
        {
            List<IAttempt> combinedAttempts = new List<IAttempt>();
            combinedAttempts.AddRange(cascade1.attempts);
            combinedAttempts.AddRange(cascade2.attempts);
            return new Move(
                mergedName,
                mergedPower,
                mergedAccuracy, 
                mergedPP, 
                mergedType, 
                attempt: new Cascade(combinedAttempts)
            );
        }   
        Move mergedMove = new Move(
            mergedName,
            mergedPower,
            mergedAccuracy, 
            mergedPP, 
            mergedType, 
            attempt: new Cascade(
                new List<IAttempt> {card1.Move.Attempt, card2.Move.Attempt}
                ) 
            );
        return mergedMove;
    }
}