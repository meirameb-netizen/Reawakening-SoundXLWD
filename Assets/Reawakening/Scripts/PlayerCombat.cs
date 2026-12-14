using UnityEngine;
using System.Collections;

public class PlayerCombat : MonoBehaviour
{
    [Header("Melee Settings")]
    public float meleeDamage = 35f;
    public float meleeRange = 2.5f;
    public float attackCooldown = 0.6f;
    public float attackAngle = 90f;

    [Header("Crowbar")]
    public Transform crowbar;
    public float swingDuration = 0.25f;
    public float swingAngle = 100f;

    [Header("Laser Gun")]
    public GameObject laserGun;
    public Transform muzzle;
    public LineRenderer laserBeam;
    public float laserDamage = 25f;
    public float laserRange = 50f;

    [Min(0.1f)]
    public float shotsPerSecond = 3f;

    public float beamDuration = 0.08f;

    [Header("Laser Audio")]
    public AudioSource gunAudio;
    public AudioClip laserSound;

    [Header("Weapon State")]
    public bool hasGun = false;

    private bool gunEquipped = false;
    private float nextAttackTime;
    private Quaternion restingRotation;
    private Coroutine beamRoutine;

    void Start()
    {
        if (crowbar != null)
            restingRotation = crowbar.localRotation;

        EquipCrowbar();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            EquipCrowbar();

        if (Input.GetKeyDown(KeyCode.Alpha2) && hasGun)
            EquipGun();

        if (Input.GetMouseButtonDown(0)
            && Time.time >= nextAttackTime)
        {
            if (gunEquipped)
            {
                nextAttackTime = Time.time +
                    1f / Mathf.Max(0.1f, shotsPerSecond);

                ShootLaser();
            }
            else
            {
                nextAttackTime = Time.time + attackCooldown;
                MeleeAttack();
            }
        }
    }

    public void UnlockGun()
    {
        hasGun = true;
        EquipGun();

        Debug.Log("Laser gun acquired");
    }

    void EquipCrowbar()
    {
        gunEquipped = false;

        if (crowbar != null)
            crowbar.gameObject.SetActive(true);

        if (laserBeam != null)
            laserBeam.enabled = false;

        if (laserGun != null)
            laserGun.SetActive(false);
    }

    void EquipGun()
    {
        if (!hasGun)
            return;

        gunEquipped = true;

        if (crowbar != null)
            crowbar.gameObject.SetActive(false);

        if (laserGun != null)
            laserGun.SetActive(true);

        if (laserBeam != null)
            laserBeam.enabled = false;
    }

    void ShootLaser()
    {
        if (muzzle == null)
            return;

        Vector3 origin = muzzle.position;
        Vector3 direction = transform.forward;
        Vector3 endPoint = origin + direction * laserRange;

        RaycastHit[] hits = Physics.RaycastAll(
            origin,
            direction,
            laserRange,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore);

        System.Array.Sort(hits,
            (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            // Ignore the player's own colliders
            if (hit.collider.transform == transform ||
                hit.collider.transform.IsChildOf(transform))
                continue;

            endPoint = hit.point;

            EnemyHealth enemy =
                hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
                enemy.TakeDamage(laserDamage);

            break;
        }

        if (laserBeam != null)
        {
            laserBeam.SetPosition(0, origin);
            laserBeam.SetPosition(1, endPoint);

            if (beamRoutine != null)
                StopCoroutine(beamRoutine);

            beamRoutine = StartCoroutine(ShowBeam());
        }

        if (gunAudio != null && laserSound != null)
            gunAudio.PlayOneShot(laserSound);
    }

    IEnumerator ShowBeam()
    {
        laserBeam.enabled = true;

        yield return new WaitForSeconds(beamDuration);

        laserBeam.enabled = false;
    }

    void MeleeAttack()
    {
        if (crowbar != null)
            StartCoroutine(SwingCrowbar());

        Collider[] hits = Physics.OverlapSphere(
            transform.position, meleeRange);

        EnemyHealth closestEnemy = null;
        float closestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            EnemyHealth enemy =
                hit.GetComponentInParent<EnemyHealth>();

            if (enemy == null)
                continue;

            Vector3 direction =
                enemy.transform.position - transform.position;

            direction.y = 0f;

            float angle = Vector3.Angle(
                transform.forward, direction);

            if (angle > attackAngle / 2f)
                continue;

            if (direction.magnitude < closestDistance)
            {
                closestDistance = direction.magnitude;
                closestEnemy = enemy;
            }
        }

        if (closestEnemy != null)
            closestEnemy.TakeDamage(meleeDamage);
    }

    IEnumerator SwingCrowbar()
    {
        Quaternion swingRotation = restingRotation *
            Quaternion.Euler(swingAngle, 0f, 0f);

        float elapsed = 0f;
        float halfDuration = swingDuration / 2f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;

            crowbar.localRotation = Quaternion.Slerp(
                restingRotation,
                swingRotation,
                elapsed / halfDuration);

            yield return null;
        }

        elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;

            crowbar.localRotation = Quaternion.Slerp(
                swingRotation,
                restingRotation,
                elapsed / halfDuration);

            yield return null;
        }

        crowbar.localRotation = restingRotation;
    }
}