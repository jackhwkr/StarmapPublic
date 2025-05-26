using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static UnityEngine.GraphicsBuffer;

public class Pathfinder : MonoBehaviour
{
    int starCount;
    float[] shortestPaths;
    GenerateStars generateStars;
    List<Star> stars;
    List<Star> navPath;

    [SerializeField]
    TMP_Dropdown dd1, dd2;

    private void Start() {
        generateStars = GetComponent<GenerateStars>();
    }

    public void Button() {
        stars = generateStars.StarList;
        Pathfind(stars[dd1.value], stars[dd2.value]);
    }

    private void Pathfind(Star start, Star target) {
        stars = target.AccessibleStars;
        if (!stars.Contains(start)) {
            Debug.Log("Jump distance is not high enough!");
            return;
        }
        foreach (Star star in stars) {
            star.gameObject.GetComponent<Image>().color = Color.white;
        }

        foreach (LineRenderer lr in transform.GetChild(0).GetComponentsInChildren<LineRenderer>()) {
            lr.startColor = Color.white;
            lr.endColor = Color.white;
        }
        starCount = target.AccessibleStars.Count;

        shortestPaths = new float[starCount];
        for (int i = 0; i < starCount; i++) {
            shortestPaths[i] = 99999999;
        }

        shortestPaths[stars.IndexOf(target)] = 0;

        SearchStar(target, 0);

        ReturnPath(start);
    }

    private void SearchStar(Star target, float distanceHere) {
        foreach (Star star in target.ConnectedStars) {
            int arrPos = 0;
            for (int i = 0; i < star.ConnectedStars.Count; i++) {
                if (star.ConnectedStars[i] == target) {
                    arrPos = i;
                    break;
                }
            }

            if (distanceHere + star.Links[arrPos].Length < shortestPaths[stars.IndexOf(star)]) {
                shortestPaths[stars.IndexOf(star)] = distanceHere + star.Links[arrPos].Length;
                SearchStar(star, distanceHere + star.Links[arrPos].Length);
            }
        }
    }

    private void ReturnPath(Star start) {
        navPath = new();
        string pathStr = FindPath(start, "");
        pathStr = pathStr[..^4];
        Debug.Log(pathStr);
        foreach (Star node in navPath) {
            node.gameObject.GetComponent<Image>().color = Color.green;
        }
        navPath[0].gameObject.GetComponent<Image>().color = Color.red;
        navPath[^1].gameObject.GetComponent<Image>().color = Color.red;
        Debug.Log($"Path length: {shortestPaths[stars.IndexOf(start)]}");

        float distance = shortestPaths[stars.IndexOf(start)];
        if (GetComponent<PathConstraints>().Fuel * 4 < distance) {
            Debug.Log($"Not enough fuel - you would need {(int)Math.Ceiling(distance / 4)}% of your max fuel for this journey.");
        } else {
            Debug.Log($"This journey will take {distance / GetComponent<PathConstraints>().Speed} days!");
        }
    }

    private string FindPath(Star star, string str) {
        navPath.Add(star);
        str += $"{star.Title} -> ";
        //Check if end reached
        if (shortestPaths[stars.IndexOf(star)] != 0) {
            float shortestPath = shortestPaths[stars.IndexOf(star.ConnectedStars[0])];
            Star nextNode = star.ConnectedStars[0];
            int selectedNum = 0;
            for (int i = 0; i < star.ConnectedStars.Count; i++) {
                if (shortestPaths[stars.IndexOf(star.ConnectedStars[i])] < shortestPath) {
                    shortestPath = shortestPaths[stars.IndexOf(star.ConnectedStars[i])];
                    nextNode = star.ConnectedStars[i];
                    selectedNum = i;
                }
            }
            star.Links[selectedNum].LR.startColor = Color.green;
            star.Links[selectedNum].LR.endColor = Color.green;
            str = FindPath(nextNode, str);
        }
        return str;
    }
}