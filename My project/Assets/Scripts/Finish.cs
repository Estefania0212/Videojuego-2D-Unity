using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene(4);
        }
        
    }


    void Start()
    {
        
    }
    void CambiarEscena()
    {
        SceneManager.LoadScene(1);
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CambiarEscena(); // Llama a la función para cambiar de escena
        }

    }
}
