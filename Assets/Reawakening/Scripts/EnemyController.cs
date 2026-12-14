using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyController : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public GameObject eyes;

    [Header("Behaviour")]
    public bool startsAwake = false;
    public float detectionRange = 15f;
    public float moveSpeed = 2.5f;
    public float stoppingDistance = 1.8f;
    public float rotationSpeed = 5f;

    private bool isAwake;
    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Automatically find the player
        if (player == null)
        {
            GameObject target =
                GameObject.FindGameObjectWithTag("Player");

            if (target != null)
                player = target.transform;
        }

        // Initialize enemy state
        isAwake = startsAwake;

        if (eyes != null)
            eyes.SetActive(isAwake);
    }

    void Update()
    {
        // Dormant enemies remain stationary
        if (!isAwake || player == null)
        {
            controller.SimpleMove(Vector3.zero);
            return;
        }

        Vector3 direction =
            player.position - transform.position;

        direction.y = 0f;

        float distance = direction.magnitude;

        // Detect the player
        if (distance <= detectionRange && distance > 0.01f)
        {
            // Rotate towards the player
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            // Approach the player
            if (distance > stoppingDistance)
            {
                controller.SimpleMove(
                    direction.normalized * moveSpeed
                );

                return;
            }
        }

        controller.SimpleMove(Vector3.zero);
    }

    public void WakeUp()
    {
        if (isAwake)
            return;

        isAwake = true;

        // Activate glowing eyes
        if (eyes != null)
            eyes.SetActive(true);

        Debug.Log(gameObject.name + ": Enemy awakened");
    }
}