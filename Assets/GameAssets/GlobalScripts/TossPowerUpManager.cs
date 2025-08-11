using UnityEngine;

public class TossPowerUpManager : MonoBehaviour
{
    [SerializeField] private GameObject _powerUpPrefab;

    public void SpawnPowerUp()
    {
        if (transform.childCount == 0)
        {
            Instantiate(_powerUpPrefab, transform);
        }
    }
}