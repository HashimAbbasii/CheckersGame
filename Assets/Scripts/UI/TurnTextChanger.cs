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


    private void Start()
    {
        turnText = GetComponent<TextMeshProUGUI>();
        textAnimator = GetComponent<Animator>();
    }

    public void ChangeTurnText(PawnColor pawnColor)
    {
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
}