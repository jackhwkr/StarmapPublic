using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderText : MonoBehaviour
{
    Slider slider;
    TMP_Text text;

    private void Start() {
        slider = GetComponentInParent<Slider>();
        text = GetComponent<TMP_Text>();
    }

    public void UpdateText() {
        text.text = $"{text.text[..text.text.IndexOf(':')]}: {slider.value}";
        if (name == "Text:\"Fuel: 100% (400pc)\"") {
            text.text = $"{text.text}% ({4*slider.value}pc)";
        }
    }
}
