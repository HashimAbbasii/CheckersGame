using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RoomSearch : MonoBehaviour
{
    public TMP_InputField searchInputField;
    public Transform scrollContent; 
    public List<RoomEntry> allRooms = new List<RoomEntry>();

    public static bool roomListActive { get; internal set; }

    void OnEnable()
    {
        allRooms = GetComponentsInChildren<RoomEntry>().ToList();
        searchInputField.onValueChanged.AddListener(FilterRooms);
    }


    [ContextMenu("ABC")]
    public void FillRooms()
    {
        //allRooms = GetComponentsInChildren<RoomEntry>().ToList();
        foreach (var rlgo in ManagerHandler.Instance.photonManager.roomListGameObject)
        {
            Debug.Log(rlgo.Key);
            Debug.Log(rlgo.Value);
        }
    }

    void FilterRooms(string searchText)
    {
        searchText = searchText.ToLower();

        if (string.IsNullOrEmpty(searchText))
        {
            foreach (var roomEntry in ManagerHandler.Instance.photonManager.roomListGameObject)
            {
                roomEntry.Value.SetActive(true);
            }
        }

        else
        {
            foreach (var roomEntry in ManagerHandler.Instance.photonManager.roomListGameObject)
            {
                roomEntry.Value.SetActive(false);
            }

            foreach (var roomEntry in ManagerHandler.Instance.photonManager.roomListGameObject.Where(t => t.Key.ToLower().Contains(searchText)))
            {
                roomEntry.Value.SetActive(true);
            }
        }
    }


}
