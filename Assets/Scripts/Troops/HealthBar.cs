using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Transform fillSprite;

    public void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        if (maxHealth <= 0) return;

        float healthPercentage = currentHealth / maxHealth;
        healthPercentage = Mathf.Clamp01(healthPercentage);
        fillSprite.localScale = new Vector3(healthPercentage, 1f, 1f);
    }
}
