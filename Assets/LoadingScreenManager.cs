using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadingScreenManager : MonoBehaviour
{
    [Header("Screens")]
    public GameObject LoadingScreen;
    public GameObject TitleScreen;
   // public GameObject ToggleButton;


    private void Start()
    {
        StartCoroutine(DelayForLoadingScreen());
    }

    public IEnumerator DelayForLoadingScreen()
    {
        yield return new WaitForSeconds(1.5f);

        LoadingScreen.gameObject.SetActive(false);
        TitleScreen.gameObject.SetActive(true);
        //ToggleButton.gameObject.SetActive(true);
        AlwaysOnCanvas.Instance.topMenu.gameObject.SetActive(true);


    }

}
