using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PawnsGenerator : MonoBehaviour
{
    public int PawnRows { get; private set; } = 3;
    public GameObject Pawn;
    public Material WhiteMaterial;
    public Material BlackMaterial;

    private TileGetter tileGetter;
    public int boardSize;

    public TurnHandler turnHandler;

    private void Awake()
    {
        tileGetter = GetComponent<TileGetter>();
        boardSize = GetComponent<ITilesGenerator>().BoardSize;
        // if (PlayerPrefs.HasKey("PawnRows"))
        //     PawnRows = PlayerPrefs.GetInt("PawnRows");
        
        
        if (ManagerHandler.Instance.dataManager.PawnRows != 0)
            PawnRows = ManagerHandler.Instance.dataManager.PawnRows;

        turnHandler = GetComponent<TurnHandler>();
    }

    // IEnumerator BlackFetch()
    // {
    //     yield return  null;
    //     for(int i = 0; i < blackPawnsList.Count; i++)
    //     {
    //         if(i==8 || i == 9 || i == 10 || i == 11)
    //         {
    //             pawnSelected.Add(blackPawnsList[i]);
    //         }
    //     }
    // }

    private void Start()
    {
        GenerateWhitePawns();
        GenerateBlackPawns();
        // blackPawnsArray = blackPawnsList.ToArray(); // Convert the list to an array
       // StartCoroutine(BlackFetch());
    }

    private void GenerateWhitePawns()
    {
        for (var rowIndex = 0; rowIndex < boardSize && rowIndex < PawnRows; ++rowIndex)
        {
            for (var columnIndex = 0; columnIndex < boardSize; ++columnIndex)
                if ((columnIndex + rowIndex) % 2 == 0)
                    GeneratePawn(columnIndex, rowIndex, PawnColor.Black);
        }
    }

    private void GenerateBlackPawns()
    {
        for (var rowIndex = boardSize - 1; rowIndex >= 0 && rowIndex >= boardSize - PawnRows; --rowIndex)
        {
            for (var columnIndex = boardSize - 1; columnIndex >= 0; --columnIndex)
                if ((rowIndex + columnIndex) % 2 == 0)
                    GeneratePawn(columnIndex, rowIndex, PawnColor.White);
        }
    }

    private void GeneratePawn(int columnIndex, int rowIndex, PawnColor pawnColor)
    {
        Transform tileTransform = tileGetter.GetTile(columnIndex, rowIndex).transform;
        GameObject instantiatedPawn = Instantiate(Pawn, tileTransform.position, Pawn.transform.rotation, tileTransform);
        if (AlwaysOnCanvas.Instance.AiMode==true)
        {

        
        switch (DataManager.Instance.currentMode)
        {



            case GameMode.BlackMode:
                instantiatedPawn.GetComponent<Renderer>().material = pawnColor == PawnColor.Black ? WhiteMaterial : BlackMaterial;
                instantiatedPawn.GetComponent<IPawnProperties>().PawnColor = pawnColor;
                if (pawnColor == PawnColor.White)
                {
                    turnHandler.whitePawns.Add(instantiatedPawn);
                    // blackPawnsList.Add(instantiatedPawn); // Add the black pawn to the list
                }
                else
                {
                    turnHandler.blackPawns.Add(instantiatedPawn);
                    // blackPawnsList.Add(instantiatedPawn); // Add the black pawn to the list
                }
                break;

            case GameMode.WhiteMode:
                instantiatedPawn.GetComponent<Renderer>().material = pawnColor == PawnColor.Black ? BlackMaterial : WhiteMaterial;
                instantiatedPawn.GetComponent<IPawnProperties>().PawnColor = pawnColor;
                if (pawnColor == PawnColor.White)
                {
                    turnHandler.whitePawns.Add(instantiatedPawn);
                    // blackPawnsList.Add(instantiatedPawn); // Add the black pawn to the list
                }
                else
                {
                    turnHandler.blackPawns.Add(instantiatedPawn);
                    // blackPawnsList.Add(instantiatedPawn); // Add the black pawn to the list
                }
                break;
            case GameMode.RandomMode:

                instantiatedPawn.GetComponent<Renderer>().material = pawnColor == PawnColor.Black ? BlackMaterial : WhiteMaterial;
                instantiatedPawn.GetComponent<IPawnProperties>().PawnColor = pawnColor;
                if (pawnColor == PawnColor.White)
                {
                    turnHandler.whitePawns.Add(instantiatedPawn);
                    // blackPawnsList.Add(instantiatedPawn); // Add the black pawn to the list
                }
                else
                {
                    turnHandler.blackPawns.Add(instantiatedPawn);
                    // blackPawnsList.Add(instantiatedPawn); // Add the black pawn to the list
                }

                break;

        }
    }
        else
        {

            instantiatedPawn.GetComponent<Renderer>().material = pawnColor == PawnColor.Black ? BlackMaterial : WhiteMaterial;
            instantiatedPawn.GetComponent<IPawnProperties>().PawnColor = pawnColor;
            if (pawnColor == PawnColor.White)
            {
                turnHandler.whitePawns.Add(instantiatedPawn);
                // blackPawnsList.Add(instantiatedPawn); // Add the black pawn to the list
            }
            else
            {
                turnHandler.blackPawns.Add(instantiatedPawn);
                // blackPawnsList.Add(instantiatedPawn); // Add the black pawn to the list
            }
        }
    }
}