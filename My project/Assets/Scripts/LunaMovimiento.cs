using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Lumin;

public class LunaMovimiento : MonoBehaviour
{
    public float Speed;
    public float JumpForce;

    private Rigidbody2D Rigidbody2D;
    private Animator Animator;
    private float Horizontal;
    private bool Grounded;
    void Start()
    {
        //Cojer el componente y meterlo dentro de luna
        Rigidbody2D = GetComponent<Rigidbody2D>();
        Animator = GetComponent<Animator>();
    }
    void Update()
    {
        //Si pulsa la a -1
        Horizontal = Input.GetAxisRaw("Horizontal");

        Animator.SetBool("running", Horizontal != 0.0f);

        if (Horizontal < 0.0f) transform.localScale = new Vector3(-1.0f, 1.0f, 1.0f);
        else if( Horizontal > 0.0f) transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);

        Debug.DrawRay(transform.position, Vector3.down * 0.8f, Color.red);
        //Para no saltar doble si esta en el suelo o no- funcion rayo
        if(Physics2D.Raycast(transform.position, Vector3.down, 0.8f))
        {
            Grounded = true;
        }
        else  Grounded = false;
        
        //Salto
        if (Input.GetKeyDown(KeyCode.W) && Grounded)
        { //LLamamos a la funcion
            Jump();
        }

    }
    private void Jump()
    {   //Poca fuerza, creamos una variable publica
        Rigidbody2D.AddForce(Vector2.up * 170);
    }

    private void FixedUpdate()
    {
        Rigidbody2D.velocity = new Vector2(Horizontal, Rigidbody2D.velocity.y);
    }
}
