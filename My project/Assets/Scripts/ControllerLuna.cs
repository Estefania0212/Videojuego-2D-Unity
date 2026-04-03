using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerLuna : MonoBehaviour
{
    public float velocidad = 15;
    public LayerMask capaSuelo;
    public float fuezaSalto = 16;
    public AudioManager audioManager;
    public float fuerzaGolpe= 500f;
    private bool puedeMoverse = true;

    public float saltosMaximos = 3;
    private Rigidbody2D rigidBody;
    private bool mirandoDerecha = true;

    private BoxCollider2D boxCollider;
    private float saltosRestantes;

    public AudioClip sonidoSalto;
    private Animator animator;
    private float xInicial, yInicial;
    private void Start()
    {

        rigidBody = GetComponent<Rigidbody2D>(); //Agregamos el componente rigbody referencia del personaje
        boxCollider = GetComponent<BoxCollider2D>();
        saltosRestantes = saltosMaximos;
        animator = GetComponent<Animator>();
        xInicial = transform.position.x;
        yInicial = transform.position.y;
    }

    void Update()
    {
        ProcesarMovimiento();
        ProcesarSalto();
    }

    bool Suelo()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, new Vector2(boxCollider.bounds.size.x, boxCollider.bounds.size.y), 0f, Vector2.down, 0.2f, capaSuelo);
        return raycastHit.collider != null;
    }

    void ProcesarSalto()
    {
        if (Suelo())
        {
            saltosRestantes = saltosMaximos;
        }

        if (Input.GetKeyDown(KeyCode.Space) && saltosRestantes > 0)
        {
            saltosRestantes--;
            rigidBody.velocity = new Vector2(rigidBody.velocity.x, 0f);
            rigidBody.AddForce(Vector2.up * fuezaSalto, ForceMode2D.Impulse);
            AudioManager.Instance.ReproducirSonido(sonidoSalto);
        }

    }
    private void ProcesarMovimiento()
    {
        if (!puedeMoverse)
        {
            return;
        }

        float inputMovimiento = Input.GetAxis("Horizontal"); //Flechas horizontales

        if (inputMovimiento != 0f)
        {
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }



        //  Rigidbody2D rigidbody = GetComponent<Rigidbody2D>(); //Agregamos el componente rigbody referencia del personaje
        rigidBody.velocity = new Vector2(inputMovimiento * velocidad, rigidBody.velocity.y); //Le anadimos la velocidas
        GestionarOrientacion(inputMovimiento);
    }

    void GestionarOrientacion(float inputMovimiento)
    {
        if ((mirandoDerecha == true && inputMovimiento < 0) || (mirandoDerecha == false && inputMovimiento > 0))
        {
            mirandoDerecha = !mirandoDerecha;
            transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);

        }
    }

    public void AplicarGolpe()
    {
        puedeMoverse = false;
        Vector2 direccionGolpe;

        if (rigidBody.velocity.x > 0)
        {
            direccionGolpe = new Vector2(-1, 1);
        }
        else
        {
            direccionGolpe = new Vector2(1, 1);
        }

        rigidBody.AddForce(direccionGolpe * fuerzaGolpe);

        StartCoroutine(EsperarYActivarMovimiento());
    }

    IEnumerator EsperarYActivarMovimiento()
    {
        yield return new WaitForSeconds(0.1f);

        while (!Suelo())
        {
            yield return null;
        }
        puedeMoverse = true;

    }

    public void Posicionar()
    {
        transform.position = new Vector2(xInicial, yInicial);
        GameManager.Instance.PerderVidas();

    }
}
