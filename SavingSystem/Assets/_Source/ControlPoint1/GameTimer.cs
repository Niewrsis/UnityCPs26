using UnityEngine;
using TMPro;
using System;

public class GameTimer : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI timerText;

    public event Action<float> OnTimerUpdated;

    private float elapsedTime = 0f;
    private float nextUpdateTime = 1f;

    private void Start()
    {
        UpdateTimerUI();
    }

    private void Update()
    {
        elapsedTime = Time.realtimeSinceStartup;

        if (elapsedTime >= nextUpdateTime)
        {
            UpdateTimerUI();
            OnTimerUpdated?.Invoke(elapsedTime);
            nextUpdateTime = elapsedTime + 1f;
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);
            timerText.text = $"{minutes:00}:{seconds:00}";
        }
    }

    public float GetElapsedTime()
    {
        return elapsedTime;
    }
}