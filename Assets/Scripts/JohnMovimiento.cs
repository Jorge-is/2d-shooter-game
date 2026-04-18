using UnityEngine;

public class JohnMovimiento : MonoBehaviour
{
    public GameObject BalaPrefab;
    public float Velocidad;
    public float FuerzaSalto;

    private Rigidbody2D Rigidbody2D;
    private Animator Animator;
    private float Horizontal;
    private bool ConectadoTierra;
    private float UltimoDisparo;
    private int vida = 10;

    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();        
        Animator = GetComponent<Animator>();
    }

    void Update()
    {
        Horizontal = Input.GetAxisRaw("Horizontal");

        if (Horizontal < 0.0f) transform.localScale = new Vector3(-1.0f, 1.0f, 1.0f);
        else if (Horizontal > 0.0f) transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);

        Animator.SetBool("running", Horizontal != 0.0f);

        //Debug.DrawRay(transform.position, Vector3.down * 0.1f, Color.red);
        if (Physics2D.Raycast(transform.position, Vector3.down, 0.1f))
        {
            ConectadoTierra = true;
        }
        else ConectadoTierra = false;

        if (Input.GetKeyDown(KeyCode.W) && ConectadoTierra)
        {
            Saltar();
        }

        if (Input.GetKey(KeyCode.Space) && Time.time > UltimoDisparo + 0.25f)
        {
            Disparar();
            UltimoDisparo = Time.time;
        }
    }

    private void Saltar()
    {
        Rigidbody2D.AddForce(Vector2.up * FuerzaSalto);
    }

    private void Disparar()
    {
        Vector3 direccion;
        if (transform.localScale.x == 1.0f) direccion = Vector3.right;
        else direccion = Vector3.left;

        GameObject bala = Instantiate(BalaPrefab, transform.position + direccion * 0.1f, Quaternion.identity);
        bala.GetComponent<BalaScript>().SetDireccion(direccion);
    }

    private void FixedUpdate()
    {
        Rigidbody2D.linearVelocity = new Vector2(Horizontal, Rigidbody2D.linearVelocity.y);
    }

    public void Golpear()
    {
        vida = vida - 1;
        if (vida == 0) Destroy(gameObject);
    }
}