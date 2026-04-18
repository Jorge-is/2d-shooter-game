using UnityEngine;

public class CamaraScript : MonoBehaviour
{
    public GameObject John;

    void Update()
    {
        if (John != null)
        {
            Vector3 posicion = transform.position;
            posicion.x = John.transform.position.x;
            transform.position = posicion;
        } 
    }
}
