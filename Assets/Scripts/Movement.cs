using UnityEngine;

public class Movement : MonoBehaviour
{
    public float velocidad = 5f;

    void Update()
    {
        Vector3 movimiento = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
        {
            movimiento = Vector3.up;
        }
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