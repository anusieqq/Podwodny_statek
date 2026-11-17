
using UnityEngine;

public class FishWander : MonoBehaviour
{
    [Header("Obszar plywania")]
    public Vector3 areaSize = new Vector3(15f, 5f, 15f);
    public float moveSpeed = 2f;

    [Header("Obracanie")]
    public float rotationSpeed = 3f;

    [Header("Ruch")]
    public float minWaitTime = 1f;
    public float maxWaitTime = 3f;

    private Vector3 targetPosition;
    private float waitTimer;
    private bool waiting;

    void Start()
    {
        ChooseNewTarget();
    }

    void Update()
    {
        if (waiting)
        {
            waitTimer -= Time.deltaTime;

            if (waitTimer <= 0)
            {
                waiting = false;
                ChooseNewTarget();
            }

            return;
        }

        Vector3 direction = targetPosition - transform.position;

        if (direction.magnitude < 0.3f)
        {
            waiting = true;
            waitTimer = Random.Range(minWaitTime, maxWaitTime);
            return;
        }

        transform.position += direction.normalized * moveSpeed * Time.deltaTime;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    void ChooseNewTarget()
    {
        Vector3 randomOffset = new Vector3(
            Random.Range(-areaSize.x / 2, areaSize.x / 2),
            Random.Range(-areaSize.y / 2, areaSize.y / 2),
            Random.Range(-areaSize.z / 2, areaSize.z / 2)
        );

        targetPosition = transform.position + randomOffset;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, areaSize);
    }
}
