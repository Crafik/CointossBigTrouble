using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private Controls _controls;

    [Header(" -= Links =- ")]
    [SerializeField] private GameObject _cameraTarget;
    [SerializeField] private Transform _playerSpawnpoint;
    [SerializeField] private CoinManager _coinManager;
    [SerializeField] private TossPowerUpManager _powerUpManager;
    [SerializeField] private GameObject _playerPrefab;

    [HideInInspector] public int coinGoal;
    [HideInInspector] public bool isGameActive;

    private List<string> _gameoverLines;
    private List<string> _victoryLines;

    private GameObject _playerVar;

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

        _gameoverLines = new List<string>
        {
            "You suck!",
            "Game over man =(",
            "Git gut maybe",
            "Play another game dude",
            "Cry about it"
        };

        _victoryLines = new List<string>
        {
            "My man! GG!",
            "Second to none!",
            "Now speedrun it!",
            "Well job! Good done!",
            "Congratulations!",
            "Top shelf!"
        };

        _controls = new Controls();
    }

    void OnEnable()
    {
        _controls.Enable();

        _controls.Keyboard.Restart.performed += OnRestartPerformed;
    }

    void OnDisable()
    {
        _controls.Keyboard.Restart.performed -= OnRestartPerformed;

        _controls.Disable();
    }

    private void OnRestartPerformed(InputAction.CallbackContext ctx)
    {
        if (!isGameActive)
        {
            if (_playerVar != null)
            {
                Destroy(_playerVar);
            }
            _playerVar = Instantiate(_playerPrefab, _playerSpawnpoint.position, Quaternion.identity);
            isGameActive = true;
        }
    }

    void Start()
    {
        OnRestartPerformed(new InputAction.CallbackContext());
    }

    public void PlayerStart(Transform player)
    {
        _cameraTarget.transform.parent = player;
        _cameraTarget.transform.position = player.position;

        _coinManager.SpawnCoins();
        _powerUpManager.SpawnPowerUp();
        UIManager.Instance.Restart();
    }

    public void PlayerDied(Transform player)
    {
        _cameraTarget.transform.parent = null;
        UIManager.Instance.GameOver(_gameoverLines[Random.Range(0, 5)]);
        isGameActive = false;
    }

    public void PlayerWon()
    {
        UIManager.Instance.GameOver(_victoryLines[Random.Range(0, 5)]);
        isGameActive = false;
    }
}