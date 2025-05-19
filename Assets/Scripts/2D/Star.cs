using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Star : MonoBehaviour
{
    List<Star> connectedStars = new List<Star>();
    public List<Star> ConnectedStars { get { return connectedStars; } }
    int id;
    public int ID { get { return id; } }

    private void Start() {
        string idStr = string.Empty;
        for (int i = 4; i < name.Length; i++) {
            idStr += name[i];
        }

        id = Convert.ToInt32(idStr);
        //Debug.Log("ID Set");
    }

    public void FindConnections(List<Star> starList) {
        Star nearestStar = (starList[0] != this) ? starList[0] : starList[1];
        foreach (Star star in starList) {
            if (star == this) continue;

            if (Vector3.Distance(transform.position, star.transform.position) < Vector3.Distance(transform.position, nearestStar.transform.position)) {
                nearestStar = star;
            }

            if (Vector3.Distance(transform.position, star.transform.position) <= 15) { //15 is good but would need work
                //Debug.Log(Vector3.Distance(transform.position, star.transform.position));
                connectedStars.Add(star);
            }
        }
        if (connectedStars.Count == 0) {
            connectedStars.Add(nearestStar);
            nearestStar.AddConnection(this);
        }
    }

    public void AddConnection(Star star) {
        connectedStars.Add(star);
    }
}
