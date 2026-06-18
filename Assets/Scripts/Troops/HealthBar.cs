using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Transform fillSprite;
    private Transform targetToFollow;
    private Vector3 floatOffset;

    public void SetupTarget(Transform target, float height)
    {
        targetToFollow = target;
        floatOffset = new Vector3(0, height, 0);
    }

    private void LateUpdate()
    {
        if (targetToFollow == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = targetToFollow.position + floatOffset;
        transform.rotation = Quaternion.identity;
    }
    public void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        if (maxHealth <= 0) return;

        float healthPercentage = currentHealth / maxHealth;
        healthPercentage = Mathf.Clamp01(healthPercentage);
        fillSprite.localScale = new Vector3(healthPercentage, 1f, 1f);
    }
}
