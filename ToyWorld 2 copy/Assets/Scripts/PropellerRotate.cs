using UnityEngine;

public class PropellerRotate : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 720f; // degrees per second
    [SerializeField] private Vector3 rotationAxis = Vector3.forward; // adjust axis as needed
    [SerializeField] private bool isSpinning = true;

    void Update()
    {
        if (isSpinning)
        {
            transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
        }
    }
}