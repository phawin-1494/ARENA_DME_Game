using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private PlayerBehaviour player;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private float smoothSpeed = 5f;

    [Header("Damage Effect")]
    [SerializeField]
    private Slider effectSlider;

    void Start()
    {
        if (player == null) player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerBehaviour>();

        // Initialize the slider values
        healthSlider.maxValue = player.maxHp;
        healthSlider.value = player.currentHp;
    }

    void Update()
    {
        // Smoothly interpolate the slider value to match player's current HP
        if (healthSlider.value != player.currentHp)
        {
            healthSlider.value = Mathf.MoveTowards(healthSlider.value, player.currentHp, smoothSpeed * Time.deltaTime * 50f);
        }

        healthSlider.value = player.currentHp;

        // The effect bar catches up slowly
        if (effectSlider.value > healthSlider.value)
        {
            effectSlider.value = Mathf.Lerp(effectSlider.value, healthSlider.value, Time.deltaTime * smoothSpeed);
        }
    }
}
