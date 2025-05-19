using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class temp : MonoBehaviour
{
    public bool hello = false;
    Star star;
    Image image;
    

    private void Start() {
        //Debug.Log($"{name}: ({transform.position.x}, {transform.position.y})");
        star = GetComponent<Star>();
        image = GetComponent<Image>();
    }

    private void Update() {
        if (hello) {
            hello = false;
            ConnectionVisualiser();
        }
    }

    private void ConnectionVisualiser() {
        image.color = Color.cyan;
        foreach (Star s in star.ConnectedStars) {
            s.GetComponent<Image>().color = Color.red;
        }
    }
}
