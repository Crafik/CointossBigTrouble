using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinSpawnpoint : MonoBehaviour
{
    private SpriteRenderer _sprite;

    private GameObject _coin;

    void Awake()
    {
        _sprite = GetComponent<SpriteRenderer>();
        _sprite.enabled = false;
    }

    public void SpawnCoin(GameObject coin)
    {
        if (_coin == null)
        {
            _coin = Instantiate(coin, transform);
        }
    }
}
