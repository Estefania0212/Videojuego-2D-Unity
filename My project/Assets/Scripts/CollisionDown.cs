using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionDown : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        FindObjectOfType<ControllerLuna>().SendMessage("Posicionar");
    }
}
