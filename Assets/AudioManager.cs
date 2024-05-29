using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public int Volume { get; set; }

    private void Awake()
    {
        Volume = 75;
    }
}
