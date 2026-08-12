using UnityEngine;

public class Movement2 : MonoBehaviour
{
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