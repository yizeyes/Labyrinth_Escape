using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class EnemyAI : MonoBehaviour
{
    public NavMeshAgent ai;
    public List<Transform> destinations;
    public Animator aiAnim;
    public float walkSpeed, chaseSpeed, minIdleTime, maxIdleTime, idleTime, sightDistance, chaseTime, minChaseTime, maxChaseTime;
    public bool walking, chasing;
    public Transform player;
    Transform currentDest;
    Vector3 dest;
    int randNum;
    public Vector3 rayCastOffset;

    [SerializeField]
    private float fieldOfViewAngle = 120f; // Ìí¼Ó£ºÊÓÒ°½Ç¶È

    void Start()
    {
        walking = true;

        if (destinations.Count > 0)
        {
            randNum = Random.Range(0, destinations.Count);
            currentDest = destinations[randNum];
        }
        else
        {
            Debug.LogWarning("EnemyAI: Destination list is empty!");
        }
    }

    void Update()
    {
        // Check if the player is within the field of view angle and not obstructed
        Vector3 directionToPlayer = player.position - transform.position;
        directionToPlayer.y = 0f; // Ignore vertical difference

        float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);

        if (angleToPlayer <= fieldOfViewAngle * 0.5f)
        {
            RaycastHit hit;
            Vector3 origin = transform.position + rayCastOffset;
            Vector3 direction = directionToPlayer.normalized;

            // Perform a raycast to check for line of sight to the player
            if (Physics.Raycast(origin, direction, out hit, sightDistance))
            {
                // Only start chasing if the first object hit is the player
                if (hit.collider.CompareTag("Player"))
                {
                    walking = false;
                    StopCoroutine("stayIdle");
                    StopCoroutine("chaseRoutine");
                    StartCoroutine("chaseRoutine");
                    chasing = true;
                }
            }
        }

        // If chasing
        if (chasing)
        {
            dest = player.position;
            ai.destination = dest;
            ai.speed = chaseSpeed;
            aiAnim.ResetTrigger("walk");
            aiAnim.ResetTrigger("idle");
            aiAnim.SetTrigger("sprint");
        }

        // If patrolling
        if (walking)
        {
            if (currentDest != null)
            {
                dest = currentDest.position;
                ai.destination = dest;
                ai.speed = walkSpeed;
                aiAnim.ResetTrigger("sprint");
                aiAnim.ResetTrigger("idle");
                aiAnim.SetTrigger("walk");

                if (ai.remainingDistance <= ai.stoppingDistance)
                {
                    aiAnim.ResetTrigger("sprint");
                    aiAnim.ResetTrigger("walk");
                    aiAnim.SetTrigger("idle");
                    ai.speed = 0;
                    StopCoroutine("stayIdle");
                    StartCoroutine("stayIdle");
                    walking = false;
                }
            }
        }
    }

    IEnumerator stayIdle()
    {
        idleTime = Random.Range(minIdleTime, maxIdleTime);
        yield return new WaitForSeconds(idleTime);

        walking = true;
        if (destinations.Count > 0)
        {
            randNum = Random.Range(0, destinations.Count);
            currentDest = destinations[randNum];
        }
        else
        {
            Debug.LogWarning("EnemyAI: Destination list is empty in stayIdle.");
        }
    }

    IEnumerator chaseRoutine()
    {
        chaseTime = Random.Range(minChaseTime, maxChaseTime);
        yield return new WaitForSeconds(chaseTime);

        walking = true;
        chasing = false;

        if (destinations.Count > 0)
        {
            randNum = Random.Range(0, destinations.Count);
            currentDest = destinations[randNum];
        }
        else
        {
            Debug.LogWarning("EnemyAI: Destination list is empty in chaseRoutine.");
        }
    }
}
