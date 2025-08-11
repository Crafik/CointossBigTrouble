using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEntity : MonoBehaviour
{
    [HideInInspector] public bool isAlive;

    [Header(" -= Links =- ")]
    [SerializeField] private GameObject _bodyPrefab;
    [SerializeField] private GameObject _legPrefab;
    [SerializeField] private GameObject _armPrefab;

    private int _coinCount;
    private int _coinGoal;
    private int _health;

    private Rigidbody2D _rigidBody;
    private PlayerAnimationController _anim;
    private PlayerInputController _input;

    void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();
        _anim = GetComponent<PlayerAnimationController>();
        _input = GetComponent<PlayerInputController>();

        _coinCount = 0;
        _health = 3;

        isAlive = true;
    }

    void Start()
    {
        UIManager.Instance.SetHealth(_health);
        UIManager.Instance.SetCoins(_coinCount);
        GameManager.Instance.PlayerStart(transform);
        _coinGoal = GameManager.Instance.coinGoal;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Collectables"))
        {
            AddCoin(collision.gameObject);
        }

        if (collision.CompareTag("Hazards"))
        {
            GetDamage(collision.transform.position);
        }

        if (collision.CompareTag("TossPowerup"))
        {
            _input.EnableToss();
            Destroy(collision.gameObject);
        }
    }

    private void AddCoin(GameObject coin)
    {
        _coinCount += 1;
        Destroy(coin);
        UIManager.Instance.SetCoins(_coinCount);

        if (_coinCount >= _coinGoal)
        {
            // here be win
            GameManager.Instance.PlayerWon();
        }
    }

    private void GetDamage(Vector3 pos)
    {
        if (GameManager.Instance.isGameActive)
        {
            _health -= 1;
            UIManager.Instance.SetHealth(_health);
        }
        if (_health < 0)
        {
            for (int i = 0; i < 5; ++i)
            {
                GameObject newPart = null;
                switch (i) // i dont like this switch case
                {
                    case 0:
                    case 1:
                        newPart = Instantiate(_armPrefab, transform.position, Quaternion.identity);
                        break;
                    case 2:
                    case 3:
                        newPart = Instantiate(_legPrefab, transform.position, Quaternion.identity);
                        break;
                    case 4:
                        newPart = Instantiate(_bodyPrefab, transform.position, Quaternion.identity);
                        break;
                    default:
                        break;
                }
                if (newPart != null)
                {
                    newPart.AddComponent<LimbSelfdestruct>();
                    Rigidbody2D partRB = newPart.GetComponent<Rigidbody2D>();
                    partRB.velocity = new Vector2(Random.Range(-1f, 1f), 1f).normalized * Random.Range(4f, 8f);
                    partRB.AddTorque(120f);
                }
                else
                {
                    Debug.LogError("Somehow \"For loop\" in \"PlayerEntity.GetDamage\" broke");
                    return;
                }
            }
            GameManager.Instance.PlayerDied(transform);
            Destroy(gameObject);
        }
        else
        {
            _input.Knockback(transform.position.x > pos.x);
        }
    }

    
}