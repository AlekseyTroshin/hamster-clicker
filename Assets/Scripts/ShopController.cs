using UnityEngine;

public class ShopController : MonoBehaviour
{
    
    [SerializeField] private CoinsController coinsController;
    [SerializeField] private AudioClip errorClip;

    private int levelCostTap = 1;
    private int costForTap = 100;

    private int levelCostInSec = 1;
    private int costInSec = 100;

    private int levelCostTapX2 = 1;
    private int costForTapX2 = 100;

    public int CostForTap { get => costForTap; set => costForTap = value; }
    public int CostInSec { get => costInSec; set => costInSec = value; }
    public int CostForTapX2 { get => costForTapX2; set => costForTapX2 = value; }
    

    public void BuyCoinsForTap()
    { 
        if (CanBuy(costForTap))
        {
            coinsController.Coins -= costForTap;

            if (levelCostTap < 3)
            {
                coinsController.CoinsForTap += 4;
                costForTap += 100;
            }
            else if (levelCostTap < 5)
            {
                coinsController.CoinsForTap += 3;
                costForTap += 200;
            }
            else
            {
                coinsController.CoinsForTap += 2;
                costForTap *= 2;
            }

            levelCostTap++;
        }
    }

    public void BuyCoinsInSec()
    { 
        if (CanBuy(costInSec))
        {
            coinsController.Coins -= costInSec;

            if (levelCostInSec < 3)
            {
                coinsController.CoinsInSec += 4;
                costInSec += 100;
            }
            else if (levelCostInSec < 5)
            {
                coinsController.CoinsInSec += 2;
                costInSec += 200;
            }
            else
            {
                coinsController.CoinsInSec += 1;
                costInSec *= 2;
            }

            levelCostInSec++;
        }
    }

    public void BuyCoinsForTapX2()
    { 
        if (CanBuy(costForTapX2))
        {
            coinsController.Coins -= costForTapX2;

            if (levelCostTapX2 < 3)
            {
                coinsController.CoinsForTap *= 2;
                costForTapX2 += 1000;
            }
            else if (levelCostTapX2 < 5)
            {
                coinsController.CoinsForTap *= 2;
                costForTapX2 += 2000;
            }
            else
            {
                coinsController.CoinsForTap *= 2;
                costForTapX2 *= 2;
            }

            levelCostTapX2++;
        }
    }

    private bool CanBuy(int cost)
    {
        if (coinsController.Coins - cost >= 0)
        {
            return true;
        }

        AudioSource.PlayClipAtPoint(errorClip, Vector3.zero);

        return false; 
    }

}
