using UnityEngine;

public class WelcomePopup : MonoBehaviour
{
    public GameObject welcomeCard;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Physics.Raycast(cam.transform.position,
                            cam.transform.forward,
                            out RaycastHit hit, 10f))
        {
            if (hit.collider.CompareTag("door"))
            {
                welcomeCard.SetActive(true);
            }
        }
        else
        {
            welcomeCard.SetActive(false);
        }
    }
}