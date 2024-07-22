using Assets.SimpleLocalization.Scripts;
using TMPro;
using UnityEngine;

public class TurnTextChanger : MonoBehaviour
{
    private TextMeshProUGUI turnText;
    private Animator textAnimator;

    [Header("TurnHighlightGameObjects")]
    public GameObject player0HighlightImg1;
    public GameObject player0HighlightImg2;

    public GameObject player1HighlightImg1;
    public GameObject player1HighlightImg2;

    [Header("PlayerNameText")]
    public LocalizedTextTMP player2Name;


    private void Start()
    {
        turnText = GetComponent<TextMeshProUGUI>();
        textAnimator = GetComponent<Animator>();

        if(ManagerHandler.Instance.dataManager.vsAI == true)
        {
            player2Name.LocalizationKey = "Text.Comp";
            LanguageManager.OnVariableChanged();
        }
        else
        {
            player2Name.LocalizationKey = "Text.Player2";
            LanguageManager.OnVariableChanged();
            
        }
      
    }

    public void ChangeTurnText(PawnColor pawnColor)
    {

        //if (DataManager.Instance.currentMode == GameMode.WhiteMode)
        //{

        //}


        if(pawnColor == PawnColor.White)
        {
            turnText.text = "White".ToUpper() + "'S TURN";

            player0HighlightImg1.gameObject.SetActive(false);
            player0HighlightImg2.gameObject.SetActive(false);

            player1HighlightImg1.gameObject.SetActive(true);
            player1HighlightImg2.gameObject.SetActive(true);

        

        }
        else
        {
            turnText.text = "Black".ToUpper() + "'S TURN";

            player0HighlightImg1.gameObject.SetActive(true);
            player0HighlightImg2.gameObject.SetActive(true);

            player1HighlightImg1.gameObject.SetActive(false);
            player1HighlightImg2.gameObject.SetActive(false);

        }
        //turnText.text = pawnColor.ToString().ToUpper() + "'S TURN";
        textAnimator.SetTrigger("NextTurn");
    }
    public void TextAnimate()
    {
        if (DataManager.Instance.currentMode == GameMode.WhiteMode)
        {
            turnText.text = "White".ToUpper() + "'S TURN";
            Debug.Log("White Turn");

            player1HighlightImg1.gameObject.SetActive(true);
            player1HighlightImg2.gameObject.SetActive(true);
            player0HighlightImg1.gameObject.SetActive(false);
            player0HighlightImg2.gameObject.SetActive(false);
        }
        else if(DataManager.Instance.currentMode == GameMode.BlackMode)
        {
            Debug.Log("Black Turn");
            turnText.text = "White".ToUpper() + "'S TURN";
            player0HighlightImg1.gameObject.SetActive(true);
            player0HighlightImg2.gameObject.SetActive(true);
            player1HighlightImg1.gameObject.SetActive(false);
            player1HighlightImg2.gameObject.SetActive(false);
        }
        //else if(DataManager.Instance.currentMode == GameMode.RandomMode)
        //{
        //    if()

        //}
    }
}