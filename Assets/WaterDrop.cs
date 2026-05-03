using UnityEngine;

public class WaterDrop : MonoBehaviour
{
    public float dropSpeed = 4f;
    public int damageValue = 2;

    void Update()
    {
        // Movimiento simple hacia abajo
        transform.Translate(Vector3.down * dropSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Bloqueo por paraguas
        if (other.CompareTag("Paraguas"))
        {
            Destroy(gameObject);
            return; // Salimos de la función para evitar errores
        }

        // Daño al reportero
        if (other.CompareTag("Reportero"))
        {
            ReporteroController controller = other.GetComponent<ReporteroController>();
            if (controller != null)
            {
                controller.TakeDamage(damageValue);
            }
            Destroy(gameObject);
            return;
        }

        // Suelo
        if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}