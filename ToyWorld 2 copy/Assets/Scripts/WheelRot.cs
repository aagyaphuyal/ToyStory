using UnityEngine;

public class WheelRot: MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 360f; // degrees per second

    public float CurrentSpeed => rotationSpeed;

    void Update()
    { 
        transform.Rotate(-Vector3.forward, rotationSpeed * Time.deltaTime, Space.Self);
    }
}
