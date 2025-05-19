using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorTracking : MonoBehaviour
{
    [SerializeField]
    GameObject interactMenu;

    Vector3 mousePosition;

    //RECTS FOR HOVER ACTIONS
    Rect gameWindow;
    Rect interactMenuRect;

    private void Start() {
        float screenWidth = Screen.width;
        float screenHeight = Screen.height;
        gameWindow = new Rect(0, 0, screenWidth, screenHeight);
        interactMenuRect = new Rect(0, 380f / 600f * screenHeight, 227f / 1067f * screenWidth, 220f / 600f * screenHeight);
    }


    private void Update() {
        mousePosition = Input.mousePosition;
        interactMenu.SetActive(interactMenuRect.Contains(mousePosition));
    }
}
