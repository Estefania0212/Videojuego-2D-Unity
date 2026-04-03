using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInicial : MonoBehaviour
{

    public void Jugar()
    {
        //Activa la escena
        SceneManager.LoadScene(3);
    }

    public void nivel1()
    {
        SceneManager.LoadScene(3);
    }

    public void Salir()
    {
        Debug.Log("Salir....");
        Application.Quit();
    }

}

