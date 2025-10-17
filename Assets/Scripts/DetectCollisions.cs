using UnityEngine;

public class DetectCollisions : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // ✅ If THIS object is a ghost and it hits the player
        if (gameObject.CompareTag("Ghost") && other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TakeHit();   // Notify player to take damage
            }

            Destroy(gameObject); // Destroy the ghost after hitting player
        }

        // ✅ If THIS object is a pumpkin and it hits the player
        if (gameObject.CompareTag("Pumpkin") && other.CompareTag("Player"))
        {
            GameManager.instance.PumpkinCollected(); // Notify GameManager
            Destroy(gameObject); // Remove pumpkin
        }
    }
}
