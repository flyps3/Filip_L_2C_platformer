
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private Image totalhealthBar;
    [SerializeField] private Image CurrentHealthBar;

    private void Start()
    {
        totalhealthBar.fillAmount = playerHealth.CurrentHealth / 10;
    }

    private void Update()
    {
        CurrentHealthBar.fillAmount = playerHealth.CurrentHealth / 10;
    }
}
