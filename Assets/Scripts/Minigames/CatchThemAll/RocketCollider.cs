using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class RocketCollider : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Star"))
        {
            Destroy(other.gameObject);
            Debug.Log("Star collected!");
        }
    }
}
