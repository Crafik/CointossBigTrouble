using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TossPowerUp : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(Vector3.forward * 180f * Time.deltaTime);
    }
}
