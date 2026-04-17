using UnityEngine;

public class HamsterTap : MonoBehaviour
{
    
    [SerializeField] AudioSource tapAudioSource;
    [SerializeField] CoinsController coinsController;

    public void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            tapAudioSource.Play();
            coinsController.IncreaceCoinsForTap();
        }
    }

}
 