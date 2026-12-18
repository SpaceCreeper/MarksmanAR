using UnityEngine;
using UnityEngine.InputSystem;

public class ShootingController : MonoBehaviour
{
    [SerializeField] private Camera arCamera;
    [SerializeField] private float maxShootDistance = 20f;
    [SerializeField] private LayerMask targetLayerMask = ~0;
    [SerializeField] private GameObject bulletHolePrefab;
    [SerializeField] private float holeSurfaceOffset = 0.001f;

    [SerializeField] private int startingAmmo = 8;
    public static int currentAmmo { get; private set; }

    void Start()
    {
        currentAmmo = startingAmmo;
    }

    private void Update()
    {
        Vector2 tapPosition;
        if (!TryGetTapPosition(out tapPosition)) return;
        
        FireAtScreenPosition(tapPosition);
    }

    /*
        Function will poll every frame for a tap
        If there is a tap, it will return the screen position and return true
        If there is no tap, it iwll return 0, 0, 0 and return false
    */
    private bool TryGetTapPosition(out Vector2 position)
    {
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            position = Pointer.current.position.ReadValue();
            return true;
        }

        position = Vector2.zero;
        return false;
    }

    private void FireAtScreenPosition(Vector2 screenPosition)
    {
        if (currentAmmo <= 0)
        {
            // Reload();
            return;
        }

        currentAmmo -= 1;

        Ray ray = arCamera.ScreenPointToRay(screenPosition);
        RaycastHit[] hits = Physics.RaycastAll(ray, maxShootDistance, targetLayerMask);

        string bestZoneName = null;
        int bestPoints = 0;
        RaycastHit bestHit = default;

        foreach (RaycastHit hit in hits)
        {
            int zonePoints = 0;
            switch (hit.collider.gameObject.name)
            {
                case "5pt Bounds":
                    zonePoints = 5;
                    break;
                case "3pt Bounds":
                    zonePoints = 3;
                    break;
                default:
                    continue;
            }

            if (zonePoints > bestPoints)
            {
                bestPoints = zonePoints;
                bestZoneName = hit.collider.gameObject.name;
                bestHit = hit;
            }

            // Draw the shot ray (red) and the surface normal at the hit point (cyan)
            Debug.DrawRay(ray.origin, ray.direction * maxShootDistance, Color.red, 3f);
            Debug.DrawRay(bestHit.point, bestHit.normal * 0.25f, Color.cyan, 3f);
        }

        if (bestPoints > 0)
        {
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.Add(bestPoints);
            }

            if (bulletHolePrefab != null)
            {
                Vector3 spawnPos = bestHit.point + (bestHit.normal * holeSurfaceOffset); // May not need offset
                Quaternion spawnRot = Quaternion.LookRotation(-bestHit.normal);
                GameObject hole = Instantiate(bulletHolePrefab, spawnPos, spawnRot);
                hole.transform.SetParent(bestHit.collider.transform, true);

                Debug.DrawRay(hole.transform.position, hole.transform.forward * 0.2f, Color.yellow, 3f);
            }

            int totalScore = ScoreManager.Instance != null ? ScoreManager.Instance.currentScore : 0;
            Debug.Log("Hit " + bestZoneName + " (+" + bestPoints + " pts). Total: " + totalScore + " | Ammo: " + currentAmmo);
            return;
        }

        // int missTotal = ScoreManager.Instance != null ? ScoreManager.Instance.currentScore : 0;
        // Debug.Log("Miss. Total: " + missTotal + " | Ammo: " + currentAmmo);
    }

    public void Reload()
    {
        currentAmmo = startingAmmo;
        Debug.Log("Reloaded! Ammo: " + currentAmmo);
    }
}