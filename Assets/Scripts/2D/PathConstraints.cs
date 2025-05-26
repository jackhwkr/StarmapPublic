using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PathConstraints : MonoBehaviour
{
    float maxJumpDist, fuel, speed;
    public float MaxJumpDist { get { return maxJumpDist; } }
    public float Fuel { get { return fuel; } }
    public float Speed { get { return speed; } }

    [SerializeField]
    Slider jumpSlider, fuelSlider, speedSlider;

    GenerateStars generateStars;
    private void Start() {
        generateStars = GetComponent<GenerateStars>();
        UpdateValues();
    }

    public void UpdateValues() {
        maxJumpDist = jumpSlider.value;
        fuel = fuelSlider.value;
        speed = speedSlider.value;
    }

    public void RegenerateLinks() {
        foreach (Transform child in transform.GetChild(0)) {
            Destroy(child.gameObject);
        }
        foreach (Star star in generateStars.StarList) {
            star.ConnectedStars.Clear();
            star.Links.Clear();
            if (star.GetComponent<Image>().color == Color.green) {
                star.GetComponent<Image>().color = Color.white;
            }
        }

        foreach (Star star in generateStars.StarList) {
            star.FindConnections(generateStars.StarList, maxJumpDist);
        }
        foreach (Star star in generateStars.StarList) {
            star.GetAccessibles();
        }
        //Debug.Log("Writing File...");
        GetComponent<ConnectTxt>().WriteFile(generateStars.StarList);
    }
}
