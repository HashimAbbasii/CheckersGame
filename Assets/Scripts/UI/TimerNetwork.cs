using System.Globalization;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TimerNetwork : MonoBehaviour
{
    public float DigitsSpacing;

    private TextMeshProUGUI timerText;
    private float time;
    private int seconds;
    private int minutes;
    private int hours;

    [Header("DisplayInPanels")]
    public TextMeshProUGUI youWinPanelTimer;
    public TextMeshProUGUI gameOverPanelTimer;
    public TextMeshProUGUI hVHPanelTimer;
    public TextMeshProUGUI pausePanelTimer;
    public TextMeshProUGUI ConnectionTimeOutTimer;
    public bool TimerRunning { get; set; }
 
    private void Start()
    {
        timerText = GetComponent<TextMeshProUGUI>();
        time = 0;
    }

    private void Update()
    {
        if (TimerRunning)
        {
            time += Time.deltaTime;
            UpdateTimer();
        }
    }

    public void DisplayTimeInPanel()
    {
        StartCoroutine(DisplayTimeCoroutine());
    }

    public IEnumerator DisplayTimeCoroutine()
    {
        while (!TimerRunning)
        {
            youWinPanelTimer.text = FormatTime(time);
            gameOverPanelTimer.text = FormatTime(time);
            hVHPanelTimer.text = FormatTime(time);
            ConnectionTimeOutTimer.text = FormatTime(time);

            yield return new WaitForSeconds(1f);
        }
        pausePanelTimer.text = FormatTime(time);
    }

    private void UpdateTimer()
    {
        SetTimerText();
    }

    private void SetTimerText()
    {
        timerText.text = FormatTime(time);
    }

    private string FormatTime(float timeValue)
    {
        int seconds = (int)(timeValue % 60);
        int minutes = (int)(timeValue / 60) % 60;
        int hours = (int)(timeValue / 3600) % 24;

        string formattedTime = hours > 0 ? string.Format("{0:D2}:{1:D2}:{2:D2}", hours, minutes, seconds) : string.Format("{0:D2}:{1:D2}", minutes, seconds);

        return formattedTime;
    }

    public void PauseTimer(bool isPaused)
    {
        TimerRunning = !isPaused;
    }
}

