
using UnityEngine;
using TMPro;
using UnityEngine.Events;

public class CountdownTimer : MonoBehaviour
{
    [Header("Настройки таймера")]
    [SerializeField] private int startMinutes = 5;
    [SerializeField] private int startSeconds = 0;

    [Header("UI")]
    [SerializeField] private TMP_Text timerText;

    [Header("События")]
    [SerializeField] private UnityEvent onTimerFinished;

    private float remainingTime;
    private bool isRunning;

    private void Start()
    {
        remainingTime = startMinutes * 60 + startSeconds;

        UpdateTimerUI();
        isRunning = true;
    }

    private void Update()
    {
        if (!isRunning)
            return;

        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;

            if (remainingTime <= 0)
            {
                remainingTime = 0;
                isRunning = false;

                UpdateTimerUI();
                onTimerFinished?.Invoke();

                return;
            }

            UpdateTimerUI();
        }
    }

    private void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void StartTimer()
    {
        if (remainingTime > 0)
            isRunning = true;
    }

    public void PauseTimer()
    {
        isRunning = false;
    }

    public void ResetTimer()
    {
        remainingTime = startMinutes * 60 + startSeconds;
        UpdateTimerUI();
        isRunning = false;
    }
}
