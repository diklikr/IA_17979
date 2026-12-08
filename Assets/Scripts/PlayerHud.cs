using UnityEngine;
using UnityEngine.UI;

public class PlayerHud : MonoBehaviour
{
    [SerializeField] private Hp playerHp;
    [SerializeField] private Slider hpSlider;

    private void OnEnable()
    {
        playerHp.HealthChanged += UpdateHealth;
        UpdateHealth(playerHp.CurrentHealth);
    }

    private void Start()
    {
        UpdateHealth(playerHp.CurrentHealth);
    }

    private void OnDisable()
    {
        if (playerHp != null)
            playerHp.HealthChanged -= UpdateHealth;
    }

    private void UpdateHealth(float health)
    {
        hpSlider.minValue = 0f;
        hpSlider.maxValue = playerHp.MaxHealth;
        hpSlider.value = health;
    }
}