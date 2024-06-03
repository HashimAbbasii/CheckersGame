using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
   
    public LanguageManager languageManager;
    public FullscreenWebGLManager fullScreenWebGLManager;
    
}
public enum Scenes
{
    MainMenu,
    Gameplay,
    Multiplayer
}