using UnityEngine;

public class TroopMovement : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 5f;

    [Tooltip("Sprite to show when troops are selected")]
    public GameObject selectionRing;

    private bool isSelected = false;
    private Vector3 targetPosition;
    private bool isMoving = false;

    private void Start()
    {
        targetPosition = transform.position;
        SetSelected(false); // Make sure the ring is off when they spawn
    }

    // Turn the green ring on/off
    public void SetSelected(bool selected)
    {
        isSelected = selected;
        if (selectionRing != null)
        {
            selectionRing.SetActive(isSelected);
        }
    }

    // The TroopController calls this when you right-click
    public void MoveTo(Vector3 target)
    {
        // Add a tiny random offset so troops don't stack
        Vector3 randomOffset = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), 0);

        targetPosition = target + randomOffset;
        isMoving = true;
    }

    private void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            // Stop moving if we are basically touching the target
            if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
            {
                isMoving = false;
            }
        }
    }
}
