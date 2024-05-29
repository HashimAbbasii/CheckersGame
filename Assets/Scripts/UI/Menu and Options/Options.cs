using UnityEngine;
using UnityEngine.UI;

public class Options : MonoBehaviour
{
    public Slider VolumeSlider;
    public Slider DifficultySlider;

    private int volume = 100;
    private int difficulty = 3;


    private void Start()
    {
        VolumeSlider.value = volume;
        DifficultySlider.value = difficulty;
    }

    private void OnDisable()
    {
        LoadValues();
        SavePlayerPrefs();
    }

    private void LoadValues()
    {
        volume = Mathf.RoundToInt(VolumeSlider.value);
        difficulty = Mathf.RoundToInt(DifficultySlider.value);
    }

    private void SavePlayerPrefs()
    {
        ManagerHandler.Instance.dataManager.SetDifficulty(difficulty);
        ManagerHandler.Instance.audioManager.Volume = volume;
    }
}