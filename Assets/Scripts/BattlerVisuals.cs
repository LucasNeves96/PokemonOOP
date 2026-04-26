using UnityEngine;

public class BattlerVisuals : MonoBehaviour
{
    [SerializeField] private TMPro.TMP_Text nameText;
    [SerializeField] private TMPro.TMP_Text levelText;
    [SerializeField] private TMPro.TMP_Text hpText;

    public void UpdateVisuals(Battler battler)
    {
        if (battler != null)
        {
            nameText.text = $"Name: {battler.Name}";
            hpText.text = $"HP: {battler.Hp}";
            levelText.text = $"Level: {battler.Level}";
        }
    }
}
