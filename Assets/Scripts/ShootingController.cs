using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShootingController : MonoBehaviour
{
    [SerializeField] private Camera arCamera;
    [SerializeField] private float maxShootDistance = 20f;
    [SerializeField] private LayerMask targetLayerMask = ~0;
    [SerializeField] private GameObject bulletHolePrefab;
    [SerializeField] private float holeSurfaceOffset = 0.001f;

    [SerializeField] private int chamberSize = 8;
    [SerializeField] private int totalAmmo = 16;
    [SerializeField] private int startingAmmo = 0;
    public static int reserveAmmo { get; private set; }
    public static int currentAmmo { get; private set; }

    [SerializeField] private AudioClip[] shotSounds;
    [SerializeField] private AudioClip reloadSound;

    void Start()
    {
        currentAmmo = 0;
        reserveAmmo = Mathf.Max(0, totalAmmo);
    }

    private void Update()
    {
        Vector2 tapPosition;
        if (!TryGetTapPosition(out tapPosition)) return;
        
        FireAtScreenPosition(tapPosition);

        if (currentAmmo <= 0 && reserveAmmo <= 0)
        {
            GameManager.Instance.DisplayPanel();
        }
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
        if (currentAmmo <= 0) return;

        currentAmmo -= 1;
        AudioManager.Instance.PlayRandomSound(shotSounds);

        Ray ray = arCamera.ScreenPointToRay(screenPosition);
        Debug.DrawRay(ray.origin, ray.direction * maxShootDistance, Color.red, 3f);

        if (!Physics.Raycast(ray, out RaycastHit hit, maxShootDistance, targetLayerMask)) return;
        
        string hitName = hit.collider.gameObject.name;
        int points = 0;

        if (!hitName.StartsWith("0pt Bounds"))
        {
            switch (hitName)
            {
                case "5pt Bounds":
                    points = 5;
                    break;
                case "3pt Bounds":
                    points = 3;
                    break;
                default:
                    return;
            }
        }

        Debug.DrawRay(hit.point, hit.normal * 0.25f, Color.cyan, 3f);
        
        if (bulletHolePrefab != null)
        {
            Vector3 spawnPos = hit.point + (hit.normal * holeSurfaceOffset);
            Quaternion spawnRot = Quaternion.LookRotation(-hit.normal);

            GameObject hole = Instantiate(bulletHolePrefab, spawnPos, spawnRot);
            hole.transform.SetParent(hit.collider.transform, true);

            Debug.DrawRay(hole.transform.position, hole.transform.forward * 0.2f, Color.yellow, 3f);
        }

        if (points > 0 && ScoreManager.Instance != null)
        {
            ScoreManager.Instance.Add(points);
        }

        int totalScore = ScoreManager.Instance != null ? ScoreManager.currentScore : 0;
        Debug.Log("Hit " + hitName + " (+" + points + " pts). Total: " + totalScore + " | Ammo: " + currentAmmo);
    }
    
    public void Reload()
    {
        if (reserveAmmo <= 0 || currentAmmo >= chamberSize) return;

        int needed = chamberSize - currentAmmo;
        int loaded = Mathf.Min(needed, reserveAmmo);

        currentAmmo += loaded;
        reserveAmmo -= loaded;

        Debug.Log("Reloaded! Ammo: " + currentAmmo);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySound(reloadSound);
        }
    }
}