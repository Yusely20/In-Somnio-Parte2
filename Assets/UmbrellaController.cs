using UnityEngine;

public class UmbrellaController : MonoBehaviour
{
    // Velocidad de movimiento del paraguas
    public float moveSpeed = 5f;
    // Límites de la pantalla (ajusta estos valores para tu juego)
    public float minX = -6.57f;
    public float maxX = 5.46f;

    void Update()
    {
        // Obtener la entrada del teclado (flechas o A/D)
        float horizontalInput = Input.GetAxis("Horizontal");

        // Calcular la nueva posición
        Vector3 newPosition = transform.position + Vector3.right * horizontalInput * moveSpeed * Time.deltaTime;

        // Limitar la posición dentro de los límites
        newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);

        // Actualizar la posición del paraguas
        transform.position = newPosition;
    }
}
