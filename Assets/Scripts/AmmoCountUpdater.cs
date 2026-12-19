using TMPro;
using UnityEngine;

public class AmmoCountUpdater : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI currentCounter;
    [SerializeField] private TextMeshProUGUI reserveCounter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int currentAmmoCount = ShootingController.currentAmmo;
        currentCounter.text = $"{currentAmmoCount:D2}";
        currentCounter.color = currentAmmoCount <= 0 ? Color.softRed : Color.white;

        int reserveAmmoCount = ShootingController.reserveAmmo;
        reserveCounter.text = $"{reserveAmmoCount:D2}";
    }
}
