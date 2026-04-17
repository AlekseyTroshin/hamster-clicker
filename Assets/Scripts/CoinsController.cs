using UnityEngine;

public class CoinsController : MonoBehaviour
{

    private int level = 1;
    private int coinsForLevelUp = 100;
    private int coinsInSec = 2;
    private int coinsForTap = 2;

    [SerializeField] private int coins = 0;

    public int Coins { get => coins; set => coins = value; }
    public int Level { get => level; set => level = value; }
    public int CoinsForLevelUp { get => coinsForLevelUp; set => coinsForLevelUp = value; }
    public int CoinsInSec { get => coinsInSec; set => coinsInSec = value; }
    public int CoinsForTap { get => coinsForTap; set => coinsForTap = value; }

    private void Start()
    {
        InvokeRepeating(nameof(IncreaceCoinsInSec), 3, 1);
    }
    private void Update()
    {
        IncreaceLevelIfCan();
    }

    public void IncreaceLevelIfCan()
    {
        if (coins >= coinsForLevelUp)
        {
            IncreaceLevel();
        }
    }

    public void IncreaceCoinsForTap()
    {
        coins += coinsForTap;
    }

    public void IncreaceLevel()
    {
        level++;

        if (level < 4)
        {
            coinsForLevelUp += 100;
        }
        else if (level < 6)
        {
            coinsForLevelUp += 300;
        }
        else
        {
            coinsForLevelUp *= 2;
        }
    }

    public void IncreaceCoinsInSec()
    {
        coins += coinsInSec;
    }

}
