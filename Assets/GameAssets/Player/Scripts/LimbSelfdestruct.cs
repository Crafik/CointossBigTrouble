using UnityEngine;

public class LimbSelfdestruct : MonoBehaviour
{
    float TTL = 2f;
    void Update()
    {
        if (TTL < 0f)
        {
            Destroy(gameObject);
        }
        TTL -= Time.deltaTime;
    }
}