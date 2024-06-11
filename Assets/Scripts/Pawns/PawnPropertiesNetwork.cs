using System.Collections;
using UnityEngine;
using Photon.Pun;
using System;

public class PawnPropertiesNetwork : MonoBehaviour, IPawnProperties
{
    public PhotonView photonView;
    public float CrownHeight;
    public float CrownAppearanceSmoothing;
    public float PositionDifferenceTolerance;
    public GameObject Crown;
    public GameObject PromotionParticles;
    public GameObject PawnSelection;

    public PawnColor PawnColor { get; set; }
    public bool IsKing { get; set; }

    private GameObject activePawnSelection;

    private void Awake()
    {
        photonView = GetComponent<PhotonView>();
    }

    private void Start()
    {
        //TileGetterNetwork t = new();

        //var tileTransform = t.GetTile((int)photonView.InstantiationData[0], (int)photonView.InstantiationData[1]).transform;

        //transform.SetParent(tileTransform);
        //GetComponent<Renderer>().material = (PawnColor)photonView.InstantiationData[2] == PawnColor.Black ? new Material("White") : new Material("Black");
        //GetComponent<IPawnProperties>().PawnColor = (PawnColor)photonView.InstantiationData[2];

        var tileTransform = GameRuleManagerNetwork.Instance.networkScriptHandler.tileGetterNetwork.GetTile((int)photonView.InstantiationData[0], (int)photonView.InstantiationData[1]).transform;

        transform.SetParent(tileTransform);
        transform.localPosition= Vector3.zero;
        transform.localRotation= Quaternion.identity;

        GetComponent<Renderer>().material = (PawnColor)photonView.InstantiationData[2] == PawnColor.Black ? GameRuleManagerNetwork.Instance.networkScriptHandler.pawnsGeneratorNetwork.WhiteMaterial : GameRuleManagerNetwork.Instance.networkScriptHandler.pawnsGeneratorNetwork.BlackMaterial;

        GetComponent<IPawnProperties>().PawnColor = (PawnColor)photonView.InstantiationData[2];

        if ((PawnColor)photonView.InstantiationData[2] == PawnColor.White)
        {
            GameRuleManagerNetwork.Instance.networkScriptHandler.turnHandlerNetwork.whitePawns.Add(gameObject);
            // blackPawnsList.Add(instantiatedPawn); // Add the black pawn to the list
        }
        else
        {
            GameRuleManagerNetwork.Instance.networkScriptHandler.turnHandlerNetwork.blackPawns.Add(gameObject);
            // blackPawnsList.Add(instantiatedPawn); // Add the black pawn to the list
        }

    }

    public TileIndex GetTileIndex()
    {
        return GetComponentInParent<TilePropertiesNetwork>().GetTileIndex();
    }

    public void PromoteToKing()
    {

        if (PawnColor == PawnColor.Black)
        {
              NetworkGameManager.Instance.networkPlayers[0].Promotion++;
        }

        else
        {
            NetworkGameManager.Instance.networkPlayers[1].Promotion++;
            //PawnMoverNetwork.Instance.playerScores[1].Promotion++;
        }

        IsKing = true;
        CreatePromotionParticles();
        StartCoroutine(AddCrown());
        PlayPromotionSound();
    }

    private void CreatePromotionParticles()
    {
        GameObject instantiatedParticles = Instantiate(PromotionParticles, transform);
        var particlesDuration = PromotionParticles.GetComponent<ParticleSystem>().main.duration;
        Destroy(instantiatedParticles, particlesDuration * 5);
    }

    private IEnumerator AddCrown()
    {
        var crownTransform = Instantiate(Crown, transform).transform;
        Vector3 targetLocalPosition = crownTransform.localPosition + Vector3.up * CrownHeight;
        while (Vector3.Distance(crownTransform.localPosition, targetLocalPosition) > PositionDifferenceTolerance)
        {
            crownTransform.localPosition = Vector3.Lerp(crownTransform.localPosition, targetLocalPosition,
                CrownAppearanceSmoothing * Time.deltaTime);
            yield return null;
        }
    }

    private void PlayPromotionSound()
    {
        // var gameAudio = GameObject.FindGameObjectWithTag("Audio").GetComponent<GameAudio>();
        //gameAudio.PlayPromotionSound();

        ManagerHandler.Instance.audioManager.PlayPromotionSound();
    }

    public void AddPawnSelection()
    {
        if (activePawnSelection != null) return;
        activePawnSelection = Instantiate(PawnSelection, transform);
    }

    public void RemovePawnSelection()
    {
        if (activePawnSelection != null)
            Destroy(activePawnSelection);
    }
}



