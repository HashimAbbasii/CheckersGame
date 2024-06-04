using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameTimeSelectorOnline : MonoBehaviour
{ 
    public void PhotonGameTimeSet(float value)
    {
        MainSceneCanvasManager.Instance.SelectTimeLimit(value);

        ManagerHandler.Instance.photonManager.referenceTime = value.ToString();

        //Create Room

    }
}
