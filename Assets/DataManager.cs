using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    [field: SerializeField]
    public int Difficulty { get; private set; }
    [field: SerializeField]
    public int BoardSize { get; private set; }
    [field: SerializeField]
    public int PawnRows { get; private set; }

    public GameRules gameRules;
    
    private void Awake()
    {
        // Difficulty = 1;
        // BoardSize = 8;
        // PawnRows = 3;
    }

    public void SetDifficulty(int value)
    {
        Difficulty = value;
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