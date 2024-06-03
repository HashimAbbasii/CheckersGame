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
        ManagerHandler.Instance.photonManager.referenceMode = ManagerHandler.Instance.dataManager.gameRules.ToString();
    }

    public void PhotonGameTimeSet()
    {
        ManagerHandler.Instance.photonManager.referenceTime = ((ManagerHandler.Instance.dataManager.TimeLimit) / 60f).ToString();
    }
}
