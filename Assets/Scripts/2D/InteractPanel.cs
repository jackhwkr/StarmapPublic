using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractPanel : MonoBehaviour
{
    enum interactModes {
        information, nagivation,
    }

    [SerializeField]
    interactModes interactMode;

    public void OnInformationButton() {
        interactMode = interactModes.information;
        transform.GetChild(2).gameObject.SetActive(true);
        transform.GetChild(4).gameObject.SetActive(false);
    }

    public void OnNavigationButton() {
        interactMode = interactModes.nagivation;
        transform.GetChild(2).gameObject.SetActive(false);
        transform.GetChild(4).gameObject.SetActive(true);
    }
}
