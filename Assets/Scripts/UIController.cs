using TMPro;
using UnityEngine;

public class UIController : MonoBehaviour
{
    [SerializeField] CoinsController coinsController;
    [SerializeField] ShopController shopController;

    [Header("Coins UI")]
    [SerializeField] TextMeshPro coinsText;
    [SerializeField] TextMeshPro levelText;
    [SerializeField] TextMeshPro coinsForLevelUpText;
    [SerializeField] TextMeshPro coinsForTapText;
    [SerializeField] TextMeshPro coinsInSecText;

    [Header("Shop UI")]
    [SerializeField] TextMeshPro costForTapText;
    [SerializeField] TextMeshPro costInSecText;
    [SerializeField] TextMeshPro costForTapX2Text;
    
    private void Update()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        coinsText.text = coinsController.Coins.ToString();
        levelText.text = coinsController.Level.ToString();
        coinsForLevelUpText.text = coinsController.CoinsForLevelUp.ToString();
        coinsForTapText.text = coinsController.CoinsForTap.ToString();
        coinsInSecText.text = coinsController.CoinsInSec.ToString();

        // UI-shop

        costForTapText.text = shopController.CostForTap.ToString();
        costInSecText.text = shopController.CostInSec.ToString();
        costForTapX2Text.text = shopController.CostForTapX2.ToString();
    }
}
