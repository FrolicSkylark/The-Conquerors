using TheConquerors.Client.Game.Entity;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Transform fillSprite;
    [SerializeField] public SpriteRenderer fillImage;

    public Color allyColor = Color.green;
    public Color enemyColor = Color.red;

    private Transform targetToFollow;
    private Vector3 worldOffset;
    private Vector3 originalFillScale;

    private const float ExtraYOffset = 0.08f;

    private void Awake()
    {
        if (fillSprite != null)
        {
            originalFillScale = fillSprite.localScale;
        }
    }

    public void SetupTarget(BaseEntity entity)
    {
        if (entity == null) return;

        targetToFollow = entity.transform;

        float topY = CalculateTopOffset(entity);
        worldOffset = new Vector3(0f, topY + ExtraYOffset, 0f);

        ResizeWidth(entity);
    }

    public void Initialize(uint entityTeamId, uint localPlayerTeamId)
    {
        if (fillImage == null) return;

        fillImage.color = entityTeamId == localPlayerTeamId ? allyColor : enemyColor;
    }

    private void LateUpdate()
    {
        if (targetToFollow == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = targetToFollow.position + worldOffset;
        transform.rotation = Quaternion.identity;
    }

    public void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        if (maxHealth <= 0f || fillSprite == null) return;

        float healthPercentage = Mathf.Clamp01(currentHealth / maxHealth);
        fillSprite.localScale = new Vector3(
            originalFillScale.x * healthPercentage,
            originalFillScale.y,
            originalFillScale.z
        );
    }

    private void ResizeWidth(BaseEntity entity)
    {
        float width = 1f;

        Collider2D col = entity.GetComponentInChildren<Collider2D>();
        if (col != null)
        {
            width = col.bounds.size.x;
        }
        else
        {
            SpriteRenderer sr = entity.GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
            {
                width = sr.bounds.size.x;
            }
        }

        Vector3 scale = transform.localScale;
        scale.x = width;
        transform.localScale = scale;
    }

    private float CalculateTopOffset(BaseEntity entity)
    {
        Collider2D col = entity.GetComponentInChildren<Collider2D>();
        if (col != null)
        {
            return col.bounds.extents.y;
        }

        SpriteRenderer sr = entity.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            return sr.bounds.extents.y;
        }

        return 0.5f;
    }
}
