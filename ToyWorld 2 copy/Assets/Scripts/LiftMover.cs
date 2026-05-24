using UnityEngine;

public class LiftMover : MonoBehaviour
{
    public Transform groundFloor;
    public Transform upperFloor;
    public float speed = 2f;
    private bool isMoving = false;
    private Transform target;

    void Update()
    {
        if (isMoving && target != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
            if (Vector3.Distance(transform.position, target.position) < 0.01f)
            {
                isMoving = false;
            }
        }
    }

    public void MoveDown()
    {
        if (Vector3.Distance(transform.position, groundFloor.position) < 0.1f)
        {
            Debug.Log("Lift is already down");
            return; // already down
        }
        target = groundFloor;
        isMoving = true;
    }

    public void MoveUp()
    {
        if (Vector3.Distance(transform.position, upperFloor.position) < 0.1f)
        {
            Debug.Log("Lift is already up");
            return; // already up
        }
        target = upperFloor;
        isMoving = true;
    }
}
