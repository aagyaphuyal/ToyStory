using UnityEngine;

public class PlaneController : MonoBehaviour
{
    [SerializeField] private Transform waypoint1;
    [SerializeField] private Transform waypoint2;
    [SerializeField] private Transform waypoint3;
    [SerializeField] private Transform waypoint4;
    [SerializeField] private float taxiSpeed = 2f;
    [SerializeField] private float flightSpeed = 10f;
    [SerializeField] private float taxiDuration = 2f;
    [SerializeField] private float climbSpeed = 2f;

    private Transform[] waypoints;
    private int waypointIndex = 0;
    private float elapsedTime = 0f;
    private bool isTaxiing = true;

    void Start()
    {
        waypoints = new Transform[] { waypoint1, waypoint2, waypoint3, waypoint4 };
    }

    void Update()
    {
        if (isTaxiing)
        {
            transform.Translate(Vector3.forward * taxiSpeed * Time.deltaTime);
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= taxiDuration)
                isTaxiing = false;
            return;
        }

        Transform target = waypoints[waypointIndex];
        if (target == null) return;

        Vector3 toTarget = target.position - transform.position;

        // Only rotate if we have meaningful horizontal direction
        Vector3 toTargetXZ = new Vector3(toTarget.x, 0f, toTarget.z);
        if (toTargetXZ.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(toTargetXZ, Vector3.up);
            // Smoothly rotate instead of snapping — prevents flipping
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, targetRotation, 90f * Time.deltaTime);
        }

        // Move horizontally
        if (toTargetXZ.sqrMagnitude > 0.01f)
        {
            Vector3 moveXZ = toTargetXZ.normalized * flightSpeed * Time.deltaTime;
            transform.position += moveXZ;
        }

        // Move vertically separately
        float newY = Mathf.MoveTowards(
            transform.position.y, target.position.y, climbSpeed * Time.deltaTime);
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        // Check arrival
        if (Vector3.Distance(transform.position, target.position) < 0.5f)
        {
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
        }
    }
}