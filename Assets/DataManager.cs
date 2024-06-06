using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class DataManager : MonoBehaviour
{
    [Header("Game Rules and Mode Related")]
    public GameRules gameRules;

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
    
    private void Awake()
    {
        Instance = this;
        // Difficulty = 1;
        // BoardSize = 8;
        // PawnRows = 3;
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
    
    
}

public enum GameRules
{
    Brazilian,
    Russian,
    English
}