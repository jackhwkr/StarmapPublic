using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarGenerator : MonoBehaviour
{
    [SerializeField]
    GameObject genericStarPrefab;

    [SerializeField]
    Transform canvas;

    [SerializeField]
    StarCountSlider scSlider;

    int maxX = 5;
    int minX = -26;

    int maxY = 10015;
    int minY = 9995;

    int maxZ = 29;
    int minZ = 4;

    int uiStage = 0; //0 = generation, 1 = selection
    int starCount;

    public void OnButtonClick() {
        starCount = scSlider.ReturnValue();
        for (int i = 0; i < starCount; i++) {
            Vector3 pos = new Vector3(Random.Range(minX, maxX), Random.Range(minY, maxY), Random.Range(minZ, maxZ));
            GameObject star = Instantiate(genericStarPrefab, pos, Quaternion.identity, transform);
            star.name = $"Star {i + 1}";
        }
        uiStage++;
        UpdateUIStage();
    }

    private void UpdateUIStage() {
        if (uiStage == 1) {
            canvas.GetChild(0).gameObject.SetActive(false);
            canvas.GetChild(1).gameObject.SetActive(true);
            canvas.GetChild(1).GetChild(0).GetChild(2).GetComponent<StarSelection>().InitialiseSlider(starCount, this);
            canvas.GetChild(1).GetChild(1).GetChild(2).GetComponent<StarSelection>().InitialiseSlider(starCount, this);
        }
    }
}
