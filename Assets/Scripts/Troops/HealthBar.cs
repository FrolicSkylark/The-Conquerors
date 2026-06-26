using TheConquerors.Shared.Network;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Transform fillSprite;
    private Transform targetToFollow;
    private Vector3 floatOffset;
    private Vector3 originalScale;
    public SpriteRenderer fillImage;
    public Color allyColor = Color.green;
    public Color enemyColor = Color.red;

    public void Initialize(uint entityTeamId, uint localPlayerTeamId)
    {
        if (entityTeamId == localPlayerTeamId)
        {
            fillImage.color = allyColor;
        }
        else
        {
            fillImage.color = enemyColor;
        }
    }

    private void Start()
    {
        if (fillSprite != null)
        {
            originalScale = fillSprite.localScale;
        }
    }

    public void SetupTarget(Transform target, float heightX, float heightY)
    {
        targetToFollow = target;
        floatOffset = new Vector3(heightX, heightY, 0);
        Collider2D troopCollider = target.GetComponentInChildren<Collider2D>();

        if (troopCollider != null)
        {
            float troopWidth = troopCollider.bounds.size.x;
            transform.localScale = new Vector3(troopWidth, transform.localScale.y, transform.localScale.z);
        }
        else
        {
            transform.localScale = new Vector3(target.localScale.x, transform.localScale.y, transform.localScale.z);
        }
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
        fillSprite.localScale = new Vector3(originalScale.x * healthPercentage, originalScale.y, originalScale.z);

    }
}
