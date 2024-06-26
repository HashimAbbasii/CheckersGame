using UnityEngine;

public class CPUPlayer : MonoBehaviour
{
    public MoveTreeBuilder MoveTreeBuilder;

    public AIPawnMover AipawnMover;
    private TileGetter tileGetter;
    private TurnHandler turnHandler;
    public AIPawnsGenerator AIPawnsGenerator;
    public GameObject[] aiPawnSelected;
    // public var fromTileIndex;
    public TileIndex tileReferenceSave;
    public TileIndex tileToReferenceSave;

    private void Start()
    {
        AipawnMover=AipawnMover.GetComponent<AIPawnMover>();
        tileGetter = GetComponent<TileGetter>();
        turnHandler = GetComponent<TurnHandler>();
    }

    public void DoPlayerMove(Move move)
    {
        MoveTreeBuilder.DoPlayerMove(move);
    }

    private bool _firstTurnAI = true;

    public void DoCPUMove()
    {
        if (DataManager.Instance.currentMode ==GameMode.WhiteMode &&_firstTurnAI)
        {
            RandomSelectPawn();
        //    FirstAiMove();
            _firstTurnAI = false;
        }
        else
        {
            if (MoveTreeBuilder.HasNextMove())
            {
                ChooseAndDoMove();
            }
            else
            {
                turnHandler.Forfeit();
            }
        }
    }

    #region _randomSelected

    public void RandomSelectPawn()
    {
        /*  Random SelectPawn    */
        Debug.Log("Ai Selected");
        for(int i = 0; i < AIPawnsGenerator.pawnSelected.Count; i++)
        {
            aiPawnSelected[i] = AIPawnsGenerator.pawnSelected[i];
        }
          int RandomPawnSelected = Random.Range(0, aiPawnSelected.Length);
        if (RandomPawnSelected == 0)
        {
            var fromTileIndex = new TileIndex(7, 5);
            tileReferenceSave = fromTileIndex;

           // var pawnIndexto= new TileIndex(6, 4);
            var pawnIndexto = new TileIndex(6, 4);
            var pawnIndex1to = new TileIndex(6, 4);
            TileIndex selectedPawnIndex = Random.Range(0, 2) == 0 ? pawnIndexto : pawnIndex1to;
            tileToReferenceSave = selectedPawnIndex;
            var fromTileClickDetector = tileGetter.GetTile(fromTileIndex).GetComponent<TileClickDetector>();
            var toTileClickDetector = tileGetter.GetTile(pawnIndexto).GetComponent<TileClickDetector>();
            fromTileClickDetector.ClickTile();
            toTileClickDetector.ClickTile();
            AipawnMover.SetparentForBegginer();
        }
        else if(RandomPawnSelected == 1)
        {
            var fromTileIndex = new TileIndex(5, 5);
            tileReferenceSave = fromTileIndex;
            var pawnIndexto = new TileIndex(4, 4);
            var pawnIndex1to= new TileIndex(6, 4);
            TileIndex selectedPawnIndex = Random.Range(0, 2) == 0 ? pawnIndexto : pawnIndex1to;
            tileToReferenceSave = selectedPawnIndex;
            var fromTileClickDetector = tileGetter.GetTile(fromTileIndex).GetComponent<TileClickDetector>();
            var toTileClickDetector = tileGetter.GetTile(selectedPawnIndex).GetComponent<TileClickDetector>();
            fromTileClickDetector.ClickTile();
            toTileClickDetector.ClickTile();
            AipawnMover.SetparentForBegginer();

        }
        else if (RandomPawnSelected == 2)
        {
            var fromTileIndex = new TileIndex(3, 5);
            tileReferenceSave = fromTileIndex;
            var pawnIndexto = new TileIndex(4, 4);
            var pawnIndex1to = new TileIndex(2, 4);
            TileIndex selectedPawnIndex = Random.Range(0, 2) == 0 ? pawnIndexto : pawnIndex1to;
            tileToReferenceSave = selectedPawnIndex;
            var fromTileClickDetector = tileGetter.GetTile(fromTileIndex).GetComponent<TileClickDetector>();
            var toTileClickDetector = tileGetter.GetTile(selectedPawnIndex).GetComponent<TileClickDetector>();
            fromTileClickDetector.ClickTile();
            toTileClickDetector.ClickTile();
            AipawnMover.SetparentForBegginer();
        }
        else if (RandomPawnSelected == 3)
        {
            var fromTileIndex = new TileIndex(1, 5);
            tileReferenceSave = fromTileIndex;
            var pawnIndexto = new TileIndex(2, 4);
            var pawnIndex1to = new TileIndex(0, 3);
            TileIndex selectedPawnIndex = Random.Range(0, 2) == 0 ? pawnIndexto : pawnIndex1to;
            tileToReferenceSave= selectedPawnIndex;
            var fromTileClickDetector = tileGetter.GetTile(fromTileIndex).GetComponent<TileClickDetector>();
            var toTileClickDetector = tileGetter.GetTile(selectedPawnIndex).GetComponent<TileClickDetector>();
            fromTileClickDetector.ClickTile();
            toTileClickDetector.ClickTile();
            AipawnMover.SetparentForBegginer();
        }

        #endregion _randomSelected

    }
    private void FirstAiMove()
    {
        var fromTileIndex = new TileIndex(5, 5);
        var toTileIndex = new TileIndex(4, 4);

        var fromTileClickDetector = tileGetter.GetTile(fromTileIndex).GetComponent<TileClickDetector>();
        var toTileClickDetector = tileGetter.GetTile(toTileIndex).GetComponent<TileClickDetector>();
      //  var aiPawn = fromAITile.GetComponentInChildren<AIPawnProperties>();
        //aiPawn.gameObject.transform.SetParent(toAITile.transform);
        
        AipawnMover.SetparentForBegginer();

        fromTileClickDetector.ClickTile();
        toTileClickDetector.ClickTile();


    }

    private void ChooseAndDoMove()
    {
        Move move = MoveTreeBuilder.ChooseNextCPUMove();
        var fromTileClickDetector = tileGetter.GetTile(move.From).GetComponent<TileClickDetector>();
        var toTileClickDetector = tileGetter.GetTile(move.To).GetComponent<TileClickDetector>();
        fromTileClickDetector.ClickTile();
        toTileClickDetector.ClickTile();
    }
}