using UnityEngine;

public class ShowCrimeData : MonoBehaviour
{
    public GameObject popupCanvas;

    private void OnMouseDown()
    {
        popupCanvas.SetActive(!popupCanvas.activeSelf);
    }
}