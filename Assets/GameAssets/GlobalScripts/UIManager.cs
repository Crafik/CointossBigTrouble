using System;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header(" -= Links =- ")]
    [SerializeField] private TextMeshProUGUI _health;
    [SerializeField] private TextMeshProUGUI _coins;
    [SerializeField] private GameObject _gameOverPanel;

    private GameObject _gameoverPanelVar;

    private const string _hpSquare = "■ ";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public void SetHealth(int hp)
    {
        _health.text = "HP: ";
        for (int i = 0; i <= hp; ++i)
        {
            _health.text += _hpSquare;
        }
    }

    public void SetCoins(int coins)
    {
        _coins.text = "Coins: " + coins.ToString("D3");
    }

    public void GameOver(string text)
    {
        _gameoverPanelVar = Instantiate(_gameOverPanel, transform);
        _gameoverPanelVar.GetComponent<TextMeshProUGUI>().text = text + "\npress R to restart";
    }

    public void Restart()
    {
        if (_gameoverPanelVar != null)
        {
            Destroy(_gameoverPanelVar); 
        }
    }
}