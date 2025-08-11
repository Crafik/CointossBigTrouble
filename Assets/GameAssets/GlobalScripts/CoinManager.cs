using UnityEngine;

public class CoinManager : MonoBehaviour
{
    [SerializeField] private GameObject _coinPrefab;

    public void SpawnCoins()
    {
        GameManager.Instance.coinGoal = transform.childCount;
        foreach (Transform child in transform)
        {
            child.GetComponent<CoinSpawnpoint>().SpawnCoin(_coinPrefab);
        }
    }
}