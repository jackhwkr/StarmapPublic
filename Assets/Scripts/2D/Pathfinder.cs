using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Collections;
using UnityEngine;

public class Pathfinder : MonoBehaviour
{
    int starCount;

    public void Button() {
        Star star = GetComponent<GenerateStars>().StarList[0];
        string path = "Assets\\Logs\\DebugLog.txt";
        if (!File.Exists(path)) {
            File.Delete(path);
        }

        StreamWriter sw = File.CreateText(path);

        sw.WriteLine("Connected Stars: {");
        foreach (Star s in star.ConnectedStars) {
            sw.WriteLine(s.ID);
        }
        sw.WriteLine("}\n\nLink Names {");
        foreach (StarLink sl in star.Links) {
            sw.WriteLine(sl.name);
        }
        sw.Write("}");

        sw.Close();
    }

    public void Pathfind(Star startStar, Star endStar) {
        starCount = GetComponent<GenerateStars>().StarCount;
        //Create list of 250 (or how many stars) bools for if each star is visited
        bool[] isStarVisited = new bool[starCount];
        float[] distances = new float[starCount];

        for (int i = 0; i < starCount; i++) {
            isStarVisited[i] = false;
            distances[i] = 9999999;
        }

        distances[GetIndex(endStar)] = 0;
        foreach (Star s in endStar.ConnectedStars) {

        }


    }

    void CheckLinks(Star star, Star previousStar) {
        bool[] pathTravelled = new bool[star.ConnectedStars.Count];
        foreach (Star s in star.ConnectedStars) {

        }
    }

    int GetIndex(Star star) {
        return star.ID - 1;
    }
}


//start on endStar
//