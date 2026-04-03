using UnityEngine;
using TMPro; // Make sure you have TextMeshPro installed

public class WaveUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private WaveManager waveManager;
    [SerializeField] private TextMeshProUGUI waveNameText;
    [SerializeField] private TextMeshProUGUI enemyCounterText;
    [SerializeField] private GameObject waveAlertPanel; // A panel that flashes at start of wave

    private void Update()
    {
        UpdateEnemyCounter();
    }

    private void UpdateEnemyCounter()
    {
        // Find all active enemies
        int count = GameObject.FindGameObjectsWithTag("Enemy").Length;
        waveNameText.text = $"Waves: {waveManager.nextWave + 1}";
        enemyCounterText.text = $"Enemies: {count}";
    }

    // Call this from the WaveManager script when a wave starts
    public void ShowWaveAlert(string name)
    {
        waveNameText.text = name;
        StopAllCoroutines();
        StartCoroutine(FlashWaveAlert());
    }

    private System.Collections.IEnumerator FlashWaveAlert()
    {
        waveAlertPanel.SetActive(true);
        yield return new WaitForSeconds(2f);
        waveAlertPanel.SetActive(false);
    }
}
