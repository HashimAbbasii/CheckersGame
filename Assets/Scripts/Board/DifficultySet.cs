using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DifficultySet : MonoBehaviour
{
    [SerializeField] public Button[] ModeSelect;

    public static DifficultySet Instance;

    // Start is called before the first frame update
   
    void Start()
    {
        Instance = this;
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
