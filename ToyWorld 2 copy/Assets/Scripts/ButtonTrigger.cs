using UnityEngine;
using TMPro;
public class ButtonTrigger : MonoBehaviour
{
    public LiftMover lift;               // reference to your LiftMover script
    public TextMeshProUGUI uiText;       // UI text element
    private bool playerInside = false;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            UpdatePrompt();
        }
    }
    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E))
        {
            // If lift is at ground → go up
            if (Vector3.Distance(lift.transform.position, lift.groundFloor.position) < 0.1f)
            {
                lift.MoveUp();
                uiText.text = "Moving lift up...";
            }
            // If lift is at upper → go down
            else if (Vector3.Distance(lift.transform.position, lift.upperFloor.position) < 0.1f)
            {
                lift.MoveDown();
                uiText.text = "Moving lift down...";
            }
            else
            {
                uiText.text = "Lift is moving...";
            }
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            uiText.text = "";
        }
    }
    private void UpdatePrompt()
    {
        // Show dynamic prompt depending on lift position
        if (Vector3.Distance(lift.transform.position, lift.groundFloor.position) < 0.1f)
            uiText.text = "Press E to go up";
        else if (Vector3.Distance(lift.transform.position, lift.upperFloor.position) < 0.1f)
            uiText.text = "Press E to go down";
        else
            uiText.text = "Lift is moving...";
    }
}