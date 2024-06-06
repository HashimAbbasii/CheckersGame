using UnityEngine;

public class AIManagerNetwork : MonoBehaviour
{
    public CPUPlayerNetwork CPUPlayer;

    private void Awake()
    {
        // if (PlayerPrefs.GetInt("VsCPU") == 1) return;
        if (ManagerHandler.Instance.dataManager.vsAI) return;
        CPUPlayer.enabled = false;
        gameObject.SetActive(false);
    }
}