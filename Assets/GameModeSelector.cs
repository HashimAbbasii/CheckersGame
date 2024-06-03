using Assets.SimpleLocalization.Scripts;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameModeSelector : MonoBehaviour
{
    public LocalizedTextTMP gameModeText;
    
    public GameObject brazilianRules;
    public GameObject russianRules;
    public GameObject englishRules;

    private int index;
    

    public void Start()
    {
        //testS = ManagerHandler.Instance.dataManager.gameRules.ToString();
        gameModeText.LocalizationKey = "MainMenu.BR";
        LanguageManager.OnVariableChanged();
    }
    public void SelectGameRulesNext()
    {
        index++;
        if (index > 2)
        {
            index = 0;
        }
        
        SelectGameRules(index);
    }

    public void SelectGameRulesPrevious()
    {
        index--;
        if (index < 0)
        {
            index = 2;
        }
        
        SelectGameRules(index);
    }


    private void SelectGameRules(int rules)
    {
        ManagerHandler.Instance.dataManager.gameRules = (GameRules)rules;

        switch (ManagerHandler.Instance.dataManager.gameRules)
        {
            case GameRules.Brazilian:
                // gameModeText.text = "Brazilian Rules";
                gameModeText.LocalizationKey = "MainMenu.BR";
                LanguageManager.OnVariableChanged();

                brazilianRules.SetActive(true);
                russianRules.SetActive(false);
                englishRules.SetActive(false);
                break;
            case GameRules.Russian:
                //gameModeText.text = "Russian Rules";
                gameModeText.LocalizationKey = "MainMenu.RR";
                LanguageManager.OnVariableChanged();

                brazilianRules.SetActive(false);
                russianRules.SetActive(true);
                englishRules.SetActive(false);
                break;
            case GameRules.English:
                // gameModeText.text = "English Rules";
                gameModeText.LocalizationKey = "MainMenu.ER";
                LanguageManager.OnVariableChanged();

                brazilianRules.SetActive(false);
                russianRules.SetActive(false);
                englishRules.SetActive(true);
                break;
        }
    }
}
