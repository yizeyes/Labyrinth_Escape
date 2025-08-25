using System.Collections;
using UnityEngine;
using StarterAssets; // Access ThirdPersonController

// -------------------------------
// ItemScript (attach to the item prefab, e.g., energyDrink)
// -------------------------------
public class ItemScript : MonoBehaviour
{
    [Header("Boost Settings")]
    public float speedBoostMultiplier = 1.5f; // e.g., 1.5x
    public float boostDuration = 10f;         // seconds

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Ensure the player has an EnergyDrinkInventory component (add if missing).
        var inventory = other.GetComponent<EnergyDrinkInventory>();
        if (inventory == null)
        {
            inventory = other.gameObject.AddComponent<EnergyDrinkInventory>();
        }

        // Give one drink with configured boost data.
        inventory.AddDrink(speedBoostMultiplier, boostDuration);

        // Destroy the item immediately on pickup.
        Destroy(gameObject);
    }
}


// -------------------------------
// EnergyDrinkInventory
// Stays on the player permanently.
// Manages J key usage, applies boost, and ALWAYS restores base speeds.
// -------------------------------
public class EnergyDrinkInventory : MonoBehaviour
{
    [Header("Key Binding")]
    public KeyCode useKey = KeyCode.J;

    private int charges = 0;                  // How many drinks the player currently has
    private float pendingMultiplier = 1.5f;   // Boost multiplier (from last picked drink)
    private float pendingDuration = 10f;      // Boost duration (from last picked drink)

    private bool isBoosting = false;
    private ThirdPersonController controller;

    // Base speeds (locked once before first boost to ensure reliable restore)
    private bool baseSpeedsLocked = false;
    private float baseMoveSpeed;
    private float baseSprintSpeed;

    // Handle overlapping/quick re-use
    private Coroutine runningBoost;

    private void Awake()
    {
        controller = GetComponent<ThirdPersonController>();
        if (controller == null)
        {
            Debug.LogWarning("[EnergyDrinkInventory] ThirdPersonController not found on player.");
        }
    }

    private void Update()
    {
        // If we have at least one drink, not currently boosting, and J is pressed -> use immediately
        if (charges > 0 && !isBoosting && Input.GetKeyDown(useKey))
        {
            UseOneDrink();
        }
    }

    /// <summary>
    /// Called on pickup. Adds one drink and stores boost config.
    /// </summary>
    public void AddDrink(float multiplier, float duration)
    {
        charges++;
        pendingMultiplier = multiplier;
        pendingDuration = duration;
    }

    /// <summary>
    /// Consume one charge immediately on use.
    /// </summary>
    private void UseOneDrink()
    {
        if (controller == null) return;

        // Lock base speeds the first time we actually use a drink
        if (!baseSpeedsLocked)
        {
            baseMoveSpeed = controller.MoveSpeed;
            baseSprintSpeed = controller.SprintSpeed;
            baseSpeedsLocked = true;
        }

        // Consume one
        charges = Mathf.Max(0, charges - 1);

        // If a boost is already running for any reason, cancel and hard-restore first
        if (runningBoost != null)
        {
            StopCoroutine(runningBoost);
            HardRestoreBaseSpeeds();
            isBoosting = false;
        }

        runningBoost = StartCoroutine(BoostRoutine(pendingMultiplier, pendingDuration));
    }

    private IEnumerator BoostRoutine(float multiplier, float duration)
    {
        isBoosting = true;

        // Apply boost instantly (from base to avoid compounding errors)
        controller.MoveSpeed = baseMoveSpeed * multiplier;
        controller.SprintSpeed = baseSprintSpeed * multiplier;

        yield return new WaitForSeconds(duration);

        // Restore to base speeds (guaranteed)
        HardRestoreBaseSpeeds();

        isBoosting = false;
        runningBoost = null;
    }

    /// <summary>
    /// Hard-restore speeds to the locked base values.
    /// </summary>
    private void HardRestoreBaseSpeeds()
    {
        // If base not locked yet (shouldn't happen after first use), fall back to current values.
        if (!baseSpeedsLocked)
        {
            baseMoveSpeed = controller != null ? controller.MoveSpeed : baseMoveSpeed;
            baseSprintSpeed = controller != null ? controller.SprintSpeed : baseSprintSpeed;
            baseSpeedsLocked = true;
        }

        if (controller != null)
        {
            controller.MoveSpeed = baseMoveSpeed;
            controller.SprintSpeed = baseSprintSpeed;
        }
    }
}
