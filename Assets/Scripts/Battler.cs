using UnityEngine;

public class Battler : MonoBehaviour
{
    public enum Elements
    {
        Fire,
        Water,
        Earth,
        Air,
        Electric,
        Fighting,
        Psychic,
        Normal
    }

    [SerializeField] public string Name;
    [SerializeField] public int Hp;
    [SerializeField] public int Level;
    [SerializeField] public Elements Type;
    [SerializeField] public Move[] Moves;
    [SerializeField] public bool IsPlayer;
    [SerializeField] private BattlerVisuals visualBattler;

    public void Awake()
    {
        UpdateText();
    }

    public void UpdateText()
    {
        if (visualBattler != null)
        {
            visualBattler.UpdateVisuals(this);
        }
    }
}