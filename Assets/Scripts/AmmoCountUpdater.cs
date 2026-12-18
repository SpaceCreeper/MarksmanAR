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
        counter.text = ShootingController.currentAmmo.ToString();
    }
}
