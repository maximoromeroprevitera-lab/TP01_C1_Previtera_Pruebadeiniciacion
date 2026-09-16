using UnityEngine;

// Error: la consigna pide que el segundo sprite use EL MISMO script de movimiento, y Movement2 es una copia de Movement con las flechas.
// Borra esta clase, expone las teclas como [SerializeField] private KeyCode en Movement y pone ese componente en los dos sprites.
public class Movement2 : MonoBehaviour
{
    // Warning: 'speed' es public, cualquier clase lo puede mutar.
    // Pasalo a [SerializeField] private float speed = 5f;
    public float speed = 5f;

    void Update()
    {
        Vector3 movement = Vector3.zero;

        if (Input.GetKey(KeyCode.UpArrow))
        {
            movement = Vector3.up;
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            movement = Vector3.down;
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            movement = Vector3.left;
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            movement = Vector3.right;
        }

        transform.position += movement * speed * Time.deltaTime;
    }
}