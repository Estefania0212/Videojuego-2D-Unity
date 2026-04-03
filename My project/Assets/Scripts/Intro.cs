using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Intro : MonoBehaviour
{
    public float tiempoAntesDelCambio = 130.0f;

    void Start()
    {
        Invoke("CambiarEscena", tiempoAntesDelCambio);
    }

    void CambiarEscena()
    {
        SceneManager.LoadScene(1);  
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CambiarEscena(); // Llama a la función para cambiar de escena
        }
    }
}
