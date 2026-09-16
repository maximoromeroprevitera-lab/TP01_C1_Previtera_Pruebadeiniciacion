using UnityEngine;

// Error: el archivo se llama Change_color.cs pero la clase se llama Changecolor. En Unity el nombre del archivo y el de la clase TIENEN que coincidir.
// Con este desfasaje el componente no se puede cargar en la escena y el cambio de color no funciona. Renombra las dos cosas a ColorChanger.
public class Changecolor : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Input.GetKeyUp(KeyCode.R))
        {
            spriteRenderer.color = new Color(
                Random.Range(0f, 1f),
                Random.Range(0f, 1f),
                Random.Range(0f, 1f)
            );
        }
    }
}