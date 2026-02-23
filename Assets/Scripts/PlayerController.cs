using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public int maxHealth = 5;

    private int currentHealth;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;

        // Mostrar vida inicial en pantalla
        FindObjectOfType<UIManager>().UpdateHealth(currentHealth);
    }

    void Update()
    {
        // Leer WASD directamente
        movement = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) movement.y += 1;
        if (Keyboard.current.sKey.isPressed) movement.y -= 1;
        if (Keyboard.current.aKey.isPressed) movement.x -= 1;
        if (Keyboard.current.dKey.isPressed) movement.x += 1;

        movement = movement.normalized; // evita que diagonal sea más rápido
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        // Feedback visual
        spriteRenderer.color = Color.red;
        Invoke(nameof(ResetColor), 0.2f);

        if (currentHealth <= 0)
        {
            FindObjectOfType<GameManager>().GameOver();
        }

        FindObjectOfType<UIManager>().UpdateHealth(currentHealth);
    }

    void ResetColor()
    {
        spriteRenderer.color = Color.blue;
    }
}