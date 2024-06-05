using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NetworkBoardHandle : MonoBehaviour
{
    [Header("Board")]
    public GameObject board;

    [Header("Board Properties")]
    public TileGetter tileGetter;
    public BorderGenerator borderGenerator;
    public PawnMover pawnMover;
    public PawnMoveValidator moveValidator;
    public MoveChecker moveChecker;
    public PromotionChecker promotionChecker;
    public TurnHandler turnHandler;
    public NetworkBoardHandle boardHandle;
    public CPUPlayer cpuPlayer;

    // Start is called before the first frame update
    [ContextMenu("Start")]
    void Start()
    {
        tileGetter=board.GetComponent<TileGetter>();
        borderGenerator=board.GetComponent<BorderGenerator>();
        pawnMover=board.GetComponent<PawnMover>();
        moveValidator=board.GetComponent<PawnMoveValidator>();
        promotionChecker=board.GetComponent<PromotionChecker>();
        turnHandler=board.GetComponent<TurnHandler>();
        boardHandle=board.GetComponent<NetworkBoardHandle>();
        cpuPlayer=board.GetComponent<CPUPlayer>();
        moveChecker=board.GetComponent<MoveChecker>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
