using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyScript : MonoBehaviour
{
    // Reference to the door's collider GameObject
    public GameObject doorCollider;

    // Reference to the UI icon that appears when key is collected
    public GameObject keyIcon;

    // Called before the first frame update
    void Start()
    {
        // Disable the key icon at the start (if assigned)
        if (keyIcon != null)
            keyIcon.SetActive(false);
        else
            Debug.LogWarning("KeyScript: keyIcon is not assigned in the Inspector.");

        // Disable the door collider at the start (if assigned)
        if (doorCollider != null)
            doorCollider.SetActive(false);
        else
            Debug.LogWarning("KeyScript: doorCollider is not assigned in the Inspector.");
    }

    // Called when another collider enters the trigger collider attached to this GameObject
    private void OnTriggerEnter(Collider other)
    {
        // Check if the player has entered the trigger
        if (other.gameObject.CompareTag("Player"))
        {
            // Show the key icon if it's assigned
            if (keyIcon != null)
                keyIcon.SetActive(true);

            // Find the player's control script and trigger the door animation
            var player = FindObjectOfType<PlayControl>();
            if (player != null && player.doorAnimator != null)
            {
                player.doorAnimator.SetBool("isCollected", true);
            }
            else
            {
                Debug.LogWarning("KeyScript: Could not find PlayControl or its doorAnimator.");
            }

            // Destroy the key object after collection
            Destroy(gameObject);
        }
    }
}
