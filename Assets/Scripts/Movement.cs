using UnityEngine;

public class Movement : MonoBehaviour
{
    // Warning: 'velocidad' es public y ademas esta en espanol. Las Pautas piden todo el codigo en ingles (los comentarios si pueden ir en espanol).
    // Cambialo por [SerializeField] private float speed = 5f; y renombra 'movimiento' a 'movement'.
    public float velocidad = 5f;

    void Update()
    {
        Vector3 movimiento = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
        {
            movimiento = Vector3.up;
        }
        // Suggestion: la cadena de else if hace que solo se aplique una direccion por frame, asi que no se puede ir en diagonal.
        // Usa if sueltos y acumula en el Vector3: if (W) movement += Vector3.up; if (S) movement += Vector3.down; etc., y despues normaliza.
        else if (Input.GetKey(KeyCode.S))
        {
            movimiento = Vector3.down;
        }
        else if (Input.GetKey(KeyCode.A))
        {
            movimiento = Vector3.left;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            movimiento = Vector3.right;
        }

        transform.position += movimiento * velocidad * Time.deltaTime;
    }
}