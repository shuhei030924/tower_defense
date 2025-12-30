using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WaveUI : MonoBehaviour
{
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI countdownText;
    public Slider waveProgressBar;

    private void Start()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnWaveChanged += OnWaveChanged;
        }
    }

    private void Update()
    {
        // Update countdown or progress if needed
    }

    void OnWaveChanged(int wave)
    {
        if (waveText != null)
        {
            waveText.text = "Wave " + wave;
        }
    }

    private void OnDestroy()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnWaveChanged -= OnWaveChanged;
        }
    }
}
