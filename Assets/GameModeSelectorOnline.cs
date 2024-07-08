using Assets.SimpleLocalization.Scripts;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameModeSelectorOnline : GameModeSelector
{
    public void PhotonGameRuleSet()
    {
       MainSceneCanvasManager.Instance.referenceMode = ManagerHandler.Instance.dataManager.gameRules.ToString();
    }

}
