using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using static DataManager;

public class DataManager : MonoBehaviour
{
    //[SerializeField] private Button[] ModeSelect;
    public GameMode currentMode;
    [Header("Game Rules and Mode Related")]
    public GameRules gameRules;
    //public enum GameMode
    //{
    //    BlackMode,
    //    WhiteMode,
    //    RandomMode
    //}

    public SceneField menuScene;
    [FormerlySerializedAs("englishScene")] public SceneField offlineScene;
    public SceneField onlineScene;

    [field: Header("Do Not Touch without Discussion")]
    [field: SerializeField]
    public float TimeLimit { get; private set; }
    
    [field: SerializeField]
    public bool vsAI { get; private set; }
    
    [field: SerializeField]
    public int Difficulty { get; private set; }
    [field: SerializeField]
    public int BoardSize { get; private set; }
    [field: SerializeField]
    public int PawnRows { get; private set; }
    public static DataManager Instance;
    public string UserName;
    public List<string> playerNames = new();
    public GameObject TutorialPanel;
    
    private void Awake()
    {
        Instance = this;
        // Difficulty = 1;
        // BoardSize = 8;
        // PawnRows = 3;
    }
    public void TutorialPanelOn()
    {
        TutorialPanel.gameObject.SetActive(true);
    }
    private void Start()
    {
        //DifficultySet.Instance.ModeSelect[0].onClick.AddListener(() => SetMode(GameMode.BlackMode));
        //DifficultySet.Instance.ModeSelect[1].onClick.AddListener(() => SetMode(GameMode.WhiteMode));
        //DifficultySet.Instance.ModeSelect[2].onClick.AddListener(() => SetMode(GameMode.RandomMode));
    }

    public void BlackMode()
    {
       // if (AlwaysOnCanvas.Instance.AiMode)
        {
            MainSceneCanvasManager.Instance.BlackMode();
           // SetMode(GameMode.BlackMode);
        }
        
    }
    public void WhiteMode()
    {
       // if (AlwaysOnCanvas.Instance.AiMode)
        {
            MainSceneCanvasManager.Instance.WhiteMode();
            //SetMode(GameMode.WhiteMode);

        }
    }
    public void RandomMode()
    {
       /// if (AlwaysOnCanvas.Instance.AiMode)
        {
            MainSceneCanvasManager.Instance.RandomMode();
        //    GameMode randomMode = Random.Range(0, 2) == 0 ? GameMode.BlackMode : GameMode.WhiteMode;
        //SetMode(randomMode);
        }
    }

    public void SetTimer(float value)
    {
        TimeLimit = value;
    }
    
    public void SetDifficulty(int value)
    {
        Difficulty = value;
    }
    public void SetAI(bool value)
    {
        vsAI = value;
    }
    
    public void SetBoardSize(int value)
    {
        BoardSize = value;
    }
    
    public void SetPawnRows(int value)
    {
        PawnRows = value;
    }
    private void SetMode(GameMode mode)
    {
        currentMode = mode;

        Debug.Log($"Current Mode: {currentMode}");

        // Add your mode handling logic here
        switch (currentMode)
        {
            case GameMode.BlackMode:
                // Handle Black Mode
                break;
            case GameMode.WhiteMode:
                // Handle White Mode
                break;
            case GameMode.RandomMode:
                // Handle Random Mode
                break;
        }

    }
      

}


public enum GameRules
{
    Brazilian,
    Russian,
    English
}
public enum GameMode
{
    BlackMode,
    WhiteMode,
    RandomMode
}