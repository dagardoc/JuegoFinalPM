using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TMP_Text healthText;
    public TMP_Text timerText;

    public void UpdateHealth(int health)
    {
        healthText.text = "Vida: " + health;
    }

    public void UpdateTimer(float time)
    {
        if (time < 0) time = 0;
        timerText.text = "Tiempo: " + Mathf.Ceil(time);
    }
}