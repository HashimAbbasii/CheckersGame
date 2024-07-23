using System.Globalization;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Assets.SimpleLocalization.Scripts;

public class TimerNetwork : MonoBehaviour
{
    public float DigitsSpacing;

    public LocalizedTextTMP timerText;
    private float time;
    private int seconds;
    private int minutes;
    private int hours;

    [Header("DisplayInPanels")]
    public LocalizedTextTMP youWinPanelTimer;
    public LocalizedTextTMP gameOverPanelTimer;
    public LocalizedTextTMP hVHPanelTimer;
    public LocalizedTextTMP pausePanelTimer;

    public LocalizedTextTMP ConnectionTimeOutTimer;
    public bool TimerRunning { get; set; }
 
    private void Start()
    {
        timerText = GetComponent<LocalizedTextTMP>();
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
            youWinPanelTimer.variableText = FormatTime(time);
            LanguageManager.OnVariableChanged();
            gameOverPanelTimer.variableText = FormatTime(time);
            LanguageManager.OnVariableChanged();
            hVHPanelTimer.variableText = FormatTime(time);
            LanguageManager.OnVariableChanged();
            ConnectionTimeOutTimer.variableText = FormatTime(time);
            LanguageManager.OnVariableChanged();

            yield return new WaitForSeconds(1f);
        }
        pausePanelTimer.variableText = FormatTime(NetworkGameManager.Instance.myNetworkPlayer.time);
        LanguageManager.OnVariableChanged();
    }

    private void UpdateTimer()
    {
        SetTimerText();
        SetCountDownTimer();
    }

    private void SetTimerText()
    {
        timerText.variableText = FormatTime(time);
        LanguageManager.OnVariableChanged();
    }

    private void SetCountDownTimer()
    {
        pausePanelTimer.variableText = FormatTime(NetworkGameManager.Instance.myNetworkPlayer.time);
        LanguageManager.OnVariableChanged();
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

