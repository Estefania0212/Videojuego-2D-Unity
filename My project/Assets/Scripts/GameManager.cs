using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public HUD hud;
    public int PuntosTotales { get; private set; }
    

    private int vidas = 3;


    void Start()
    {

    }


    void Update()
    {

    }
    void Awake()
    {
     if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.Log("Mas de un game manager");
        }
    }

    public void PerderVidas()
    {
        vidas -= 1;

        if(vidas == 0)
        {
            SceneManager.LoadScene(3);
        }

        hud.DesactivarVida(vidas);
    }

    public bool RecuperarVida()
    {
        if(vidas == 3)
        {
            return false;
        }
        hud.ActivarVida(vidas);
        vidas += 1;
        return true;
        
    }

    public void SumarPuntos(int puntosASumar)
    {
        PuntosTotales += puntosASumar;
  
        hud.ActualizarPuntos(PuntosTotales);
    }

   

  
}
