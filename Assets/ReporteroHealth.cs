using UnityEngine;
using System.Collections;
using TMPro; // IMPORTANTE: Esto permite usar el texto de la pantalla

public class ReporteroController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 3f;
    public float minX = -6.57f;
    public float maxX = 5.46f;
    private bool movingRight = true;

    [Header("Salud")]
    public int maxHealth = 20;
    public int currentHealth;

    [Header("Efectos Visuales")]
    public Sprite damageSprite;
    private Sprite normalSprite;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    [Header("Interfaz de Usuario")]
    public TextMeshProUGUI healthText; // Arrastra aquí tu texto de la jerarquía

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        normalSprite = spriteRenderer.sprite;
        currentHealth = maxHealth;

        ActualizarTextoVida(); // Mostrar vida al iniciar
    }

    void Update()
    {
        // Movimiento automático
        float movement = moveSpeed * Time.deltaTime;
        if (!movingRight) movement *= -1;
        transform.Translate(Vector3.right * movement);

        // Voltear sprite
        if (movement > 0) transform.localScale = new Vector3(6, 6, 1);
        else if (movement < 0) transform.localScale = new Vector3(-6, 6, 1);

        // Límites
        if (transform.position.x >= maxX && movingRight) movingRight = false;
        else if (transform.position.x <= minX && !movingRight) movingRight = true;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        ActualizarTextoVida(); // Actualizar el marcador en pantalla

        // Efecto visual de daño
        StopAllCoroutines();
        StartCoroutine(FlashDamage());

        if (currentHealth <= 0)
        {
            if (healthText != null) healthText.text = "¡MOJADO! GAME OVER";
            Time.timeScale = 0;
        }
    }

    void ActualizarTextoVida()
    {
        if (healthText != null)
        {
            healthText.text = "Vida: " + currentHealth;
        }
    }

    IEnumerator FlashDamage()
    {
        spriteRenderer.sprite = damageSprite;
        if (animator != null) animator.enabled = false;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.sprite = normalSprite;
        if (animator != null) animator.enabled = true;
    }
}