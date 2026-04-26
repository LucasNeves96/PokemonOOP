using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class Battle : MonoBehaviour
{
    [SerializeField] private Battler attacker;
    [SerializeField] private Battler defender;

    public Battler Attacker { get; private set; }
    public Battler Defender { get; private set; }
    public List<Card> CardsToMerge { get; private set; } = new List<Card>();

    private void Awake()
    {
        Attacker = attacker;
        Defender = defender;
        Attacker.Moves = new Move[] {new Move(MoveDatabase.Thunderbolt), new Move (MoveDatabase.ParalyzingShock), new Move(MoveDatabase.TripleKick)}; 
        Defender.Moves = new Move[] {new Move(MoveDatabase.Thunderbolt), new Move (MoveDatabase.ParalyzingShock), new Move(MoveDatabase.TripleKick)};
        Debug.Log($"<color={Constants.ANNOUNCER_COLOR}><b>Battle Started!</b> \nAttacker:</color> <color={Constants.PLAYER_COLOR}>{Attacker.Name}</color>, <color={Constants.ANNOUNCER_COLOR}>Defender:</color> <color={Constants.OPPONENT_COLOR}>{Defender.Name}</color>");
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Example of executing an attempt
            if(CardsToMerge.Count == 2)
            {
                Debug.Log($"<color={Constants.ANNOUNCER_COLOR}>Attempting to merge cards:</color> <color=cyan>{CardsToMerge[0].Move.Name}</color> <color={Constants.ANNOUNCER_COLOR}>and</color> <color=cyan>{CardsToMerge[1].Move.Name}</color>");
                var mergedMove = MoveMerger.MergeCards(CardsToMerge[0],CardsToMerge[1]);
                TurnManager.instance.spawnCard(mergedMove);
                if (mergedMove != null)
                {
                    Debug.Log($"<color={Constants.ANNOUNCER_COLOR}>Merged Move Created:</color> <color=cyan>{mergedMove.Name}</color> with Power {mergedMove.Power}");
                }
                else
                {
                    Debug.Log($"<color={Constants.ANNOUNCER_COLOR}>Failed to merge cards:</color> <color=cyan>{CardsToMerge[0].Move.Name}</color> and <color=cyan>{CardsToMerge[1].Move.Name}</color>");
                } 
                CardsToMerge.Clear();
            }
        }

        if(Input.GetKeyDown(KeyCode.Mouse1))
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit2D hit = Physics2D.GetRayIntersection(ray);
            if (hit.collider != null)
            {
                Card card = hit.collider.GetComponent<Card>();
                if (card != null)
                {
                    if(CardsToMerge.Contains(card))
                    {
                        CardsToMerge.Remove(card);
                        card.Unselect();
                        Debug.Log($"<color={Constants.ANNOUNCER_COLOR}>Card removed from merging selection:</color> <color=cyan>{card.Move.Name}</color>. Total cards selected: {CardsToMerge.Count}");
                        return;
                    }
                    if(CardsToMerge.Count >= 2)
                    {
                        Debug.Log($"<color={Constants.ANNOUNCER_COLOR}>Already selected 2 cards for merging. Please press Space to merge or clear selection.</color>");
                        return;
                    }
                    card.OnRightClick(); // Pass null since we're not using event data here
                    CardsToMerge.Add(card);
                    Debug.Log($"<color={Constants.ANNOUNCER_COLOR}>Card added for merging:</color> <color=cyan>{card.Move.Name}</color>. Total cards selected: {CardsToMerge.Count}");
                }
            }
        }
    }

    public void SwitchAttackerDefender()
    {
        var temp = Attacker;
        Attacker = Defender;
        Defender = temp;
        Debug.Log($"<color={Constants.ANNOUNCER_COLOR}>Switched Roles!</color> <color={Constants.ANNOUNCER_COLOR}>Attacker:</color> <color=cyan>{Attacker.Name}</color>, <color={Constants.ANNOUNCER_COLOR}>Defender:</color> <color=cyan>{Defender.Name}</color>");
    }
}
