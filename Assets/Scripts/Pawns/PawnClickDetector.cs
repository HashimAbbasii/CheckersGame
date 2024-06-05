using UnityEngine;

public class PawnClickDetectorNetwork : MonoBehaviour
{
    private void OnMouseDown()
    {
        GetComponentInParent<TileClickDetector>().ChildPawnClicked();
    }
}
