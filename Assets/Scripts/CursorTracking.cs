using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorTracking : MonoBehaviour
{
    [SerializeField]
    GameObject constraintsPanel, selectorPanel;
    Animator constraintsAnimator, selectorAnimator;

    Vector3 mousePosition;

    //RECTS FOR HOVER ACTIONS
    Rect gameWindow;
    Rect constraintsMenuRect, selectorPanelRect;

    private void Start() {
        constraintsAnimator = constraintsPanel.GetComponent<Animator>();
        selectorAnimator = selectorPanel.GetComponent<Animator>();
        float screenWidth = Screen.width;
        float screenHeight = Screen.height;
        gameWindow = new Rect(0, 0, screenWidth, screenHeight);
        constraintsMenuRect = new Rect(0, 380f / 600f * screenHeight, 227f / 1067f * screenWidth, 220f / 600f * screenHeight);
        selectorPanelRect = new Rect(1170f / 1502f * screenWidth, 512f / 845f * screenHeight, (1502f - 1170f) / 1502f * screenWidth, 300f / 845f * screenHeight);
    }


    private void Update() {
        mousePosition = Input.mousePosition;
        constraintsAnimator.SetBool("MouseHover", constraintsMenuRect.Contains(mousePosition));
        selectorAnimator.SetBool("MouseHover", selectorPanelRect.Contains(mousePosition));
        Debug.Log(mousePosition);
    }
}
