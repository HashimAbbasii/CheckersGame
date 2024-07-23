using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public int Volume { get; set; }

    public AudioSource vfxAudioSource;
    public AudioSource musicAudioSource;
    public AudioMixer audioMixer;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        Volume = 75;

    }
   


    [Header("Audio Clips")]
    public AudioClip pawnPlacement;
    public AudioClip buttonClicked;
    public AudioClip promotionSound;

    public AudioClip actionSuccess;
    public AudioClip actionFail;
    
    public AudioClip gameWin;
    public AudioClip gameLose;
    public AudioClip menuMusic;
    public AudioClip gameMusic;



    public void PlayPromotionSound()
    {
        vfxAudioSource.PlayOneShot(promotionSound);
    }


    public void ButtonClicked()
    {
        vfxAudioSource.PlayOneShot(buttonClicked);
    }

    public void PlayPawnSound()
    {
        vfxAudioSource.PlayOneShot(pawnPlacement);
    }



    public void GameWon()
    {
        musicAudioSource.PlayOneShot(gameWin);
    }

    public void StartGame()
    {
        //LobbyManager.Instance.StartGame();
        PlayMenuMusic();


    }
    public void GameLost()
    {
        musicAudioSource.PlayOneShot(gameLose);
    }


    public void PlayMenuMusic()
    {
        if (musicAudioSource.isPlaying)
            musicAudioSource.Stop();
        musicAudioSource.clip = menuMusic;

        musicAudioSource.loop = true;
        musicAudioSource.Play();
    }


    public void PlayGameMusic()
    {
        if (musicAudioSource.isPlaying)
            musicAudioSource.Stop();
        musicAudioSource.clip = gameMusic;

        musicAudioSource.loop = true;
        musicAudioSource.Play();
    }



    public void ToggleMusicSound(bool toggle)
    {
        if (toggle)
        {
            audioMixer.SetFloat("Music", 0f);
        }
        else
        {
            audioMixer.SetFloat("Music", -80f);
        }

        List<int> list = new List<int>();

    }

    public void StopMusic()
    {
        if (musicAudioSource.isPlaying)
            musicAudioSource.Stop();
    }

    public void ToggleVFXSound(bool toggle)
    {
        if (toggle)
        {
            audioMixer.SetFloat("VFX", 0f);
        }
        else
        {
            audioMixer.SetFloat("VFX", -80f);
        }
    }
}
