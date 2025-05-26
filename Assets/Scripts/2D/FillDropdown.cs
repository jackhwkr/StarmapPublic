using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FillDropdown : MonoBehaviour
{
    private void Start() {
        List<string> ddOptions = new();
        for (int i = 0; i < 250; i++) {
            ddOptions.Add($"Star {i + 1}");
        }
        GetComponent<TMP_Dropdown>().AddOptions(ddOptions);
    }
}
