using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class FillDropdown : MonoBehaviour
{
    int selectedValue;
    TMP_Dropdown dropdown;
    TMP_Dropdown otherDropdown;

    [SerializeField]
    GenerateStars generateStars;

    private void Start() {
        dropdown = GetComponent<TMP_Dropdown>();
        foreach (TMP_Dropdown dd in transform.parent.GetComponentsInChildren<TMP_Dropdown>()) {
            otherDropdown = (dd != this) ? dd : otherDropdown;
        }
        List<string> ddOptions = new();
        for (int i = 0; i < 250; i++) {
            ddOptions.Add($"Star {i + 1}");
        }
        dropdown.AddOptions(ddOptions);
        selectedValue = dropdown.value;
    }

    public void OnValueChange() {
        if (otherDropdown.value != selectedValue) {
            generateStars.StarList[selectedValue].GetComponent<Image>().color = Color.white;
        }
        selectedValue = dropdown.value;
        generateStars.StarList[selectedValue].GetComponent<Image>().color = Color.red;
    }
}
