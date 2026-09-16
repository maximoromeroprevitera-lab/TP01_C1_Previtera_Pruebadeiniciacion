using UnityEngine;

public class Rotation : MonoBehaviour
{
    // Warning: 'rotationAmount' es public, cualquier clase lo puede mutar.
    // Pasalo a [SerializeField] private float rotationAmount = 10f;
    public float rotationAmount = 10f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            transform.Rotate(0f, 0f, rotationAmount);
        }
        else if (Input.GetKeyDown(KeyCode.E))
        {
            transform.Rotate(0f, 0f, -rotationAmount);
        }
    }
}