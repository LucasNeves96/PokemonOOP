using UnityEngine;
using TMPro;
public class VisualMove : MonoBehaviour
{
    [SerializeField] public TMP_Text titleText;
    [SerializeField] public TMP_Text descriptionText;
    [SerializeField] public Card card;

    public void UpdateText(Move move)
    {
        titleText.text = move.Name;
        descriptionText.text = $"Power: {move.Power}\nAccuracy: {move.Accuracy}%\nPP: {move.PP}\nType: {move.Type}";
    }
}