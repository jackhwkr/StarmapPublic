using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StarCountSlider : MonoBehaviour
{
    [SerializeField]
    TMP_Text starCountText;

    Slider slider;

    private void Start() {
        slider = GetComponent<Slider>();
    }

    public void OnValueChange() {
        starCountText.text = slider.value.ToString();
    }

    public int ReturnValue() {
        return (int)slider.value;
    }
}
