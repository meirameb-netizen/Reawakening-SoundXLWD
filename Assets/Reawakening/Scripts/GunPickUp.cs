using UnityEngine;

public class GunPickup : MonoBehaviour
{
    public PlayerCombat playerCombat;
    public float pickupRange = 2.5f;

    void Update()
    {
        if (playerCombat == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            playerCombat.transform.position
        );

        if (distance <= pickupRange &&
            Input.GetKeyDown(KeyCode.E))
        {
            playerCombat.UnlockGun();
            gameObject.SetActive(false);
        }
    }
}