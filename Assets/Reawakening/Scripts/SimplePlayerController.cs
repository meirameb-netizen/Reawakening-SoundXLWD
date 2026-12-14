
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimplePlayerController : MonoBehaviour
{
    public Transform cameraTransform;
    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    [Header("Hover Audio")]
    public AudioSource hoverStartSource;
    public AudioSource hoverLoopSource;
    public AudioClip hoverStartSound;
    public AudioClip hoverLoopSound;
    [Range(0f, 1f)] public float startupVolume = 1f;
    [Range(0f, 1f)] public float idleVolume = 0.35f;
    [Range(0f, 1f)] public float movingVolume = 0.7f;
    [Range(0f, 1f)] public float sprintVolume = 1f;
    public float idlePitch = 0.9f;
    public float movingPitch = 1f;
    public float sprintPitch = 1.15f;
    public float audioResponse = 5f;

    [Header("Jump Audio")]
    [Range(0f, 1f)] public float jumpVolume = 1f;
    public float jumpPitch = 1.3f;
    public float jumpAudioResponse = 10f;

    private CharacterController controller;
    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Start()
    {
        if (hoverStartSource != null && hoverStartSound != null)
            hoverStartSource.PlayOneShot(hoverStartSound, startupVolume);

        if (hoverLoopSource != null && hoverLoopSound != null)
        {
            hoverLoopSource.clip = hoverLoopSound;
            hoverLoopSource.loop = true;
            hoverLoopSource.volume = 0f;
            hoverLoopSource.pitch = idlePitch;
            hoverLoopSource.Play();
        }
    }

    void Update()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 direction =
            (forward * vertical + right * horizontal).normalized;

        float speed = Input.GetKey(KeyCode.LeftShift)
            ? sprintSpeed : moveSpeed;

        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 movement = direction * speed;
        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);
        UpdateHoverAudio();

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, target, 12f * Time.deltaTime);
        }
    }
    void UpdateHoverAudio()
    {
        if (hoverLoopSource == null || hoverLoopSound == null)
            return;

        Vector3 velocity = controller.velocity;
        velocity.y = 0f;
        float speed = velocity.magnitude;
        float walkFraction = Mathf.Clamp01(speed / Mathf.Max(0.01f, moveSpeed));
        float sprintFraction = Mathf.Clamp01((speed - moveSpeed) /
            Mathf.Max(0.01f, sprintSpeed - moveSpeed));
        float targetVolume = Mathf.Lerp(idleVolume, movingVolume, walkFraction);
        float targetPitch = Mathf.Lerp(idlePitch, movingPitch, walkFraction);
        targetVolume = Mathf.Lerp(targetVolume, sprintVolume, sprintFraction);
        targetPitch = Mathf.Lerp(targetPitch, sprintPitch, sprintFraction);
        bool ascending = !controller.isGrounded && controller.velocity.y > 0f;
        if (ascending)
        {
            targetVolume = Mathf.Max(targetVolume, jumpVolume);
            targetPitch = Mathf.Max(targetPitch, jumpPitch);
        }

        float response = ascending ? jumpAudioResponse : audioResponse;
        float blend = 1f - Mathf.Exp(-Mathf.Max(0.01f, response) * Time.deltaTime);
        hoverLoopSource.volume = Mathf.Lerp(hoverLoopSource.volume, targetVolume, blend);
        hoverLoopSource.pitch = Mathf.Lerp(hoverLoopSource.pitch, targetPitch, blend);
    }
}
