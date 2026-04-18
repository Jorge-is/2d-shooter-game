using UnityEngine;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class BalaScript : MonoBehaviour
{
    public AudioClip Sonido;
    public float Velocidad;

    private Rigidbody2D Rigidbody2D;
    private Vector2 Direccion;

    void Start()
    {
        Rigidbody2D = GetComponent<Rigidbody2D>();
        Camera.main.GetComponent<AudioSource>().PlayOneShot(Sonido);
    }

    private void FixedUpdate()
    {
        Rigidbody2D.linearVelocity = Direccion * Velocidad;
    }

    public void SetDireccion(Vector2 direccion)
    {
        Direccion = direccion;
    }

    public void DestruirBala()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        JohnMovimiento john = collision.GetComponent<JohnMovimiento>();
        GruntScript grunt = collision.GetComponent<GruntScript>();
        if (john != null)
        {
            john.Golpear();
        }
        if (grunt != null)
        {
            grunt.Golpear();
        }
        DestruirBala();
    }
}
