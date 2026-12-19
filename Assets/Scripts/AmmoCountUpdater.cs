using TMPro;
using UnityEngine;

public class AmmoCountUpdater : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI counter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        counter = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        int currentAmmoCount = ShootingController.currentAmmo;
        counter.text = $"{currentAmmoCount:D2}";
        counter.color = currentAmmoCount <= 0 ? Color.softRed : Color.white;
    }
}
