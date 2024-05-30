using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MarksAssets.FullscreenWebGL;
using status = MarksAssets.FullscreenWebGL.FullscreenWebGL.status;
using navigationUI = MarksAssets.FullscreenWebGL.FullscreenWebGL.navigationUI;

public class FullscreenWebGLManager : MonoBehaviour
{
    public void EnterFullscreen()
    {
        var fss = FindObjectsOfType<FullscreenWebGLSettings>(true);
        foreach (var s in fss)
        {
            s.EnterFullscreen();
        }
    }

    public void ExitFullscreen()
    {
        var fss = FindObjectsOfType<FullscreenWebGLSettings>(true);
        foreach (var s in fss)
        {
            s.ExitFullscreen();
        }
    }
}
