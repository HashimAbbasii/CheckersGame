using System.Globalization;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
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
    public bool TimerRunning { get; set; }

    private void Start()
    {
        timerText = GetComponent<TextMeshProUGUI>();
        time = 0;
    }
    
    private void Update()
    {
        if (!TimerRunning) return;
        time += Time.deltaTime;
        UpdateTimer();
    }
    public void DisplayTimeInPanel()
    {
        StartCoroutine(DisplayTimeCoroutine());
    }
    public IEnumerator DisplayTimeCoroutine()
    {
        while (TimerRunning)
        {
            
            youWinPanelTimer.text = timerText.text;
            gameOverPanelTimer.text = timerText.text;
            hVHPanelTimer.text = timerText.text;
            pausePanelTimer.text = timerText.text;
            yield return new WaitForSeconds(1f);
        }
    }
    private void UpdateTimer()
    {
        UpdateTimerValues();
        SetTimerText();
    }

    private void UpdateTimerValues()
    {
        seconds = (int) (time % 60);
        minutes = (int) (time / 60) % 60;
        hours = (int) (time / 60 / 60) % 24;
    }

    private void SetTimerText()
    {
        timerText.text = GetFormatedTimerValue(minutes) + ':' + GetFormatedTimerValue(seconds);
        if (hours > 0)
            timerText.text = GetFormatedTimerValue(hours) + ':' + timerText.text;

    }

    private string GetFormatedTimerValue(int timeValue)
    {
        //return "<mspace=" + DigitsSpacing.ToString("F2", CultureInfo.CreateSpecificCulture("en-US")) + "em>" +
        //       timeValue.ToString("00") + "</mspace>";

        return "<mspace=" + DigitsSpacing.ToString("F2", CultureInfo.CreateSpecificCulture("en-US")) + "em>" +
               timeValue.ToString("00") + "</mspace>";
    }
}