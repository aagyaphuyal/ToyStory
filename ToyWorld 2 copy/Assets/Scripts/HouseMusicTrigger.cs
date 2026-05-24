using UnityEngine;

public class HouseMusicTrigger : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource houseMusic;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            houseMusic.Play();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            houseMusic.Stop();
    }
}
