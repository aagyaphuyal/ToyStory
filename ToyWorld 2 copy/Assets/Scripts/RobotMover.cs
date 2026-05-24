using UnityEngine;

public class RobotMover : MonoBehaviour
{
    [SerializeField] private WheelRotator wheel; // drag wheel here
    [SerializeField] private float wheelRadius = 0.5f;

    void Update()
    {
        if (wheel == null) return;

        float angularSpeedRad = wheel.CurrentSpeed * Mathf.Deg2Rad;
        float linearSpeed = angularSpeedRad * wheelRadius;

        transform.Translate(Vector3.forward * linearSpeed * Time.deltaTime, Space.Self);
    }
}
