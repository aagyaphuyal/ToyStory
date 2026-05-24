using UnityEngine;

public class CatController : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints; // Drag all waypoints here in Inspector
    [SerializeField] private float speed = 5f;
    private int currentIndex = 0;

    private const float CLOSE_DISTANCE = 1f;

    private void Update()
    {
        if (waypoints.Length == 0) return;

        Transform target = waypoints[currentIndex];
        Vector3 direction = target.position - transform.position;
        direction.y = 0; // keep car on ground plane
        float distance = direction.magnitude;

        if (distance > CLOSE_DISTANCE)
        {
            // Move towards target
            Vector3 moveDir = direction.normalized;
            transform.Translate(moveDir * speed * Time.deltaTime, Space.World);

            // Rotate car to face target
            if (moveDir != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 2f);
            }
        }
        else
        {
            // Switch to next waypoint (loop back to start)
            currentIndex = (currentIndex + 1) % waypoints.Length;
        }
    }
}
