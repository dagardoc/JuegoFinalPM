using UnityEngine;

public class ClickManager : MonoBehaviour
{
    void Update()
    {
        // Detecta click izquierdo del mouse
        if (Input.GetMouseButtonDown(0))
        {
            // Convierte la posición del mouse a coordenadas del mundo
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // Raycast 2D en la posición del mouse
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null)
            {
                // Comprueba si el objeto tiene EnemyAI
                EnemyAI enemy = hit.collider.GetComponent<EnemyAI>();
                if (enemy != null)
                {
                    enemy.TakeClickDamage();
                }
            }
        }
    }
}