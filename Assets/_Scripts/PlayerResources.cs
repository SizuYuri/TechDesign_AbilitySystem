using UnityEngine;
using UnityEngine.UI;

public class PlayerResources : MonoBehaviour
{
    [Header("Mana")]
    public float maxMana = 100f;
    public float currentMana;

    [Header("UI")]
    public Text manaText;

    private void Start()
    {
        currentMana = maxMana;
        UpdateUI();
    }

    public bool SpendMana(float amount)
    {
        if (currentMana < amount)
            return false;

        currentMana -= amount;
        UpdateUI();
        return true;
    }

    public void RestoreMana(float amount)
    {
        currentMana = Mathf.Min(currentMana + amount, maxMana);
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (manaText != null)
            manaText.text = $"Mana: {currentMana:F0}/{maxMana:F0}";
    }
}