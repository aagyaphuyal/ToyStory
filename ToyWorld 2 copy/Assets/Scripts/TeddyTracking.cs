using UnityEngine;

public class TeddyTracking : MonoBehaviour
{
    Transform child; // reference to child when nearby

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            child = other.transform; // start tracking
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            child = null; // stop tracking
        }
    }

    void Update()
    {
        if (child != null)
        {
            // Direction to child
            Vector3 lookPos = child.position - transform.position;
            lookPos.y = 0; // keep teddy upright

            // Smooth rotation toward child
            Quaternion targetRotation = Quaternion.LookRotation(lookPos);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Time.deltaTime * 2f // adjust speed
            );
        }
    }
}
