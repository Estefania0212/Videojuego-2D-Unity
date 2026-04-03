using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamaraController : MonoBehaviour
{

    public Transform personaje;
 
    private float tamanoCamara;
    private float anchoCamara;

    void Start()
    {
        tamanoCamara = Camera.main.orthographicSize;
        anchoCamara = tamanoCamara * 2;
    }


    void Update()
    {
        
    }
}
