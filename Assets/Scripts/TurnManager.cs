using Unity.VisualScripting;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    [SerializeField] Object moveVisualizerPrefab;
    [SerializeField] Battle battle;
    [SerializeField] Transform handTransform;
    public static TurnManager instance { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            instance = this;
        }
    }

    

    public void Start()
    {
        StartBattle();
    }
    public void StartBattle()
    {
        int totalMoves = battle.Attacker.Moves.Length;
        float spacing = 2.2f; // Adjust spacing as needed
        float startX = -5.6f; // Place moves to the left of the screen
        float startY = -2.8f;
        for(int i = 0; i < totalMoves; i++)
        {
            Move move = battle.Attacker.Moves[i];
            Vector3 spawnPosition = new Vector3(startX + (i * spacing), startY, 0); // Adjust spacing as needed
            var card = Instantiate(moveVisualizerPrefab, spawnPosition, Quaternion.identity, handTransform).GetComponent<Card>();
            card.Initialize(move);
            card.UpdateText(move);
        }
        TurnStart();
    }
    public void OnCardSelected(Card selectedCard)
    {
        Debug.Log($"Player selected move: {selectedCard.Move.Name}");
        ExecuteTurn(selectedCard);
    }

    public void ExecuteTurn(Card selectedCard)
    {
        selectedCard.Move.Execute(battle);
        AfterTurn();
        InvertAttackerDefender();

        //Opponent's turn
        Debug.Log(" ------ <color=red>Opponent's</color> Turn! ------");
        Debug.Log($"<color=red>Opponent</color> is selecting a move... {battle.Attacker.Name} has {battle.Attacker.Moves.Length} moves to choose from.");
        Move opponentMove = battle.Attacker.Moves[Random.Range(0, battle.Attacker.Moves.Length)];
        Debug.Log($"<color=red>Opponent</color> selected move: {opponentMove.Name}");
        opponentMove.Execute(battle);
        AfterTurn();
        InvertAttackerDefender();
        TurnStart();
    }

    public void AfterTurn()
    {
        // do stuff
    }

    public void TurnStart()
    {
        Debug.Log(" ------ It's <color=orange><b>your</b></color> Turn! ------");
    }

    public void spawnCard(Move move)
    {
        Vector3 spawnPosition = new Vector3(0, 0, 0); // Adjust spawn position as needed
        var card = Instantiate(moveVisualizerPrefab, spawnPosition, Quaternion.identity, handTransform).GetComponent<Card>();
        card.Initialize(move);
        card.UpdateText(move);
    }

    public void InvertAttackerDefender()
    {
        battle.SwitchAttackerDefender();
    }
}