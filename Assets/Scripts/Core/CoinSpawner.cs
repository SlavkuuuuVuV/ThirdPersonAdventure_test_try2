using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private Coinsettings coinSettings;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (var coins in coinSettings.coinsList)
        {
            Instantiate(coinPrefab, coins.position, coinPrefab.transform.rotation);
        }
        
    }

    // Update is called once per frame
    void Awake()
    {
        
    }
}
