using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Star : MonoBehaviour
{
    List<Star> connectedStars = new();
    public List<Star> ConnectedStars { get { return connectedStars; } }

    int id;
    public int ID { get { return id; } }

    string title;
    public string Title { get { return title; } }

    List<StarLink> links = new();
    public List<StarLink> Links { get { return links; } }

    List<Star> accessibleStars = new();
    public List<Star> AccessibleStars { get { return accessibleStars; } }

    private void Start() {
        string idStr = string.Empty;
        for (int i = 4; i < name.Length; i++) {
            idStr += name[i];
        }

        id = Convert.ToInt32(idStr);

        //TEMPTITLE
        title = name;

        transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = title;
    }

    public void FindConnections(List<Star> starList, float checkDist) {
        Star nearestStar = (starList[0] != this) ? starList[0] : starList[1];
        foreach (Star star in starList) {
            if (star == this) continue;

            if (Vector3.Distance(transform.position, star.transform.position) < Vector3.Distance(transform.position, nearestStar.transform.position)) {
                nearestStar = star;
            }

            if (Vector3.Distance(transform.position, star.transform.position) <= checkDist) {
                connectedStars.Add(star);
            }
        }
        if (connectedStars.Count == 0) {
            connectedStars.Add(nearestStar);
            nearestStar.AddConnection(this);
        }
    }

    public void GetAccessibles() {
        accessibleStars = new();
        accessibleStars.Add(this);
        FollowConnection(this);
    }

    private void FollowConnection(Star star) {
        foreach (Star cStar in star.ConnectedStars) {
            if (!accessibleStars.Contains(cStar)) {
                accessibleStars.Add(cStar);
                if (!cStar.AccessibleStars.Contains(this)) {
                    cStar.AccessibleStars.Add(this);
                }
                FollowConnection(cStar);
            }
        }
    }

    public void AddConnection(Star star) {
        connectedStars.Add(star);
    }

    public void AddLink(StarLink link) {
        links.Add(link);
    }
    public void ShowInfo() {
        //Debug.Log(title);
        transform.GetChild(0).gameObject.SetActive(!transform.GetChild(0).gameObject.activeSelf);
    }
}
