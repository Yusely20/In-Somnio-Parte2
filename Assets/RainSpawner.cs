using UnityEngine;

public class RainSpawner : MonoBehaviour
{
    // El Prefab de la gota de agua
    public GameObject waterDropPrefab;
    // Velocidad de caída
    public float dropSpawnRate = 0.2f; // Gotas por segundo
    // Límites de generación de gotas
    public float minXSpawn = -8f;
    public float maxXSpawn = 8f;

    // Temporizador para controlar el spawn
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        // Si es hora de generar una gota
        if (timer >= dropSpawnRate)
        {
            // Generar una gota en una posición aleatoria dentro de los límites
            Vector3 spawnPosition = new Vector3(Random.Range(minXSpawn, maxXSpawn), transform.position.y, 0f);
            Instantiate(waterDropPrefab, spawnPosition, Quaternion.identity);

            // Reiniciar el temporizador
            timer = 0f;
        }
    }
}
