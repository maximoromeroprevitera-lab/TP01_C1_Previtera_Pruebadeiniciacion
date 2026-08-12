using UnityEngine;

public class Rotation : MonoBehaviour
{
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