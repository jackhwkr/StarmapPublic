using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarLink : MonoBehaviour
{
    LineRenderer lr;
    public LineRenderer LR { get { return lr; } }

    float length;
    public float Length { get { return length; } }

    Star[] stars = new Star[2];
    public Star[] Stars { get { return stars; } }

    private void Start() {
        lr = GetComponent<LineRenderer>();
        length = Vector3.Distance(lr.GetPosition(0), lr.GetPosition(1));
    }

    public void CreateLink(Star start, Star end) {
        start.AddLink(this);
        end.AddLink(this);
        stars[0] = start;
        stars[1] = end;
    }
}
