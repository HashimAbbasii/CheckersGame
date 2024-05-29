using UnityEngine;
using UnityEngine.SceneManagement;

public class PlaySceneLoader : MonoBehaviour
{
    public MenuAudio MenuAudio;

    public void LoadPlayScene()
    {
        //Omer and Hashim Scene Load Here
        SceneManager.LoadScene("English", LoadSceneMode.Single);
    }

    public void FadeMenuMusic()
    {
        MenuAudio.FadeMenuMusic();
    }
}