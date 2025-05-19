using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StarSelection : MonoBehaviour
{
    [SerializeField]
    Color colour;

    Slider slider;
    StarGenerator starGen;
    Outline selectedOutline;

    bool outlineDetection = false;

    private void Awake() {
        slider = GetComponent<Slider>();
    }

    public void InitialiseSlider(int starCount, StarGenerator sg) {
        slider.maxValue = starCount;
        starGen = sg;
        selectedOutline = starGen.transform.GetChild(0).GetComponent<Outline>();
        outlineDetection = true;
    }

    private void Update() {
        if (outlineDetection) {
            if (selectedOutline.enabled == false) selectedOutline.enabled = true;
        }
    }

    public void OnValueChange() {
        outlineDetection = false;
        selectedOutline.enabled = false;
        Debug.Log($"{name}: Disabled outline for {selectedOutline.name}");
        selectedOutline = starGen.transform.GetChild((int)slider.value - 1).GetComponent<Outline>();
        selectedOutline.OutlineColor = colour;
        selectedOutline.enabled = true;
        outlineDetection = true;
        //selectedOutline.OutlineColor = colour;
        Debug.Log($"{name}: Enabled outline for {selectedOutline.name}");
        //starGen.transform.GetChild(selectedStar - 1).GetComponent<Outline>().enabled = true;
    }
}
