using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemigo : MonoBehaviour
{

    public float velocidad;

    public Transform controladorSuelo;

    public float distancia;

    public bool moviendoDerecha;

    private Rigidbody2D rb;



    /*public float cooldownAtaque= 5;*/
   /* private bool puedeAtacar = true;*/

  /*  private SpriteRenderer spriteRenderer;*/

        void Start()
    {

        rb = GetComponent<Rigidbody2D>();
       /* spriteRenderer  = GetComponent<SpriteRenderer>();*/
    }

    private void FixedUpdate()
    {
        RaycastHit2D informacionSuelo = Physics2D.Raycast(controladorSuelo.position, Vector2.down, distancia);
        rb.velocity = new Vector2(velocidad, rb.velocity.y);

        if(informacionSuelo == false)
        {
            Girar();
        }
    }

    private void Girar()
    {
        moviendoDerecha = !moviendoDerecha; // Cambia la dirección
        transform.eulerAngles = new Vector3(0, transform.eulerAngles.y + 180, 0);
        velocidad *= -1;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(controladorSuelo.transform.position, controladorSuelo.transform.position + Vector3.down * distancia);           
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            /*if (!puedeAtacar)
            {
                return;
            }
            */
           /* puedeAtacar = false;
            Color color = spriteRenderer.color;
            color.a = 0.05f;
            spriteRenderer.color = color;
           */
            GameManager.Instance.PerderVidas();

            other.gameObject.GetComponent<ControllerLuna>().AplicarGolpe();

           /* Invoke("ReactivarAtaque", cooldownAtaque);*/
        }
    }
    /*
    void ReactivarAtaque()
    {
       puedeAtacar = true;
        Color c = spriteRenderer.color;
        c.a = 1f;
        spriteRenderer.color = c;
    }*/



    

    // Update is called once per frame
    void Update()
    {
        
    }
}
