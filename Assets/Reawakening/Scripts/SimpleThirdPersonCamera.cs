
using UnityEngine;

public class SimpleThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 5f;
    public float sensitivity = 3f;

    private float yaw;
    private float pitch = 15f;

    void Start()
    {
        yaw = target.eulerAngles.y;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        yaw += Input.GetAxis("Mouse X") * sensitivity;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity;
        pitch = Mathf.Clamp(pitch, -25f, 65f);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 focus = target.position + Vector3.up * 1.5f;

        transform.position = focus - rotation * Vector3.forward * distance;
        transform.rotation = rotation;
    }
}
