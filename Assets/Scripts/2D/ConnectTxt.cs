using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;

public class ConnectTxt : MonoBehaviour
{
    readonly String filePath = "Assets\\Logs\\Connections.txt";
    List<Star> starList;
    Transform lineParent;

    [SerializeField]
    GameObject linePrefab;

    private void Start() {
        lineParent = transform.GetChild(0);
    }

    public void WriteFile(List<Star> sl) {
        starList = sl;
        StarFile();

        if (!File.Exists(filePath)) {
            File.Delete(filePath);
        }

        StreamWriter sw = File.CreateText(filePath);

        foreach (Star star in starList) {
            foreach (Star connectedStar in star.ConnectedStars) {
                if (star.ID < connectedStar.ID) {
                    sw.WriteLine($"{star.ID}-{connectedStar.ID}");
                }
            }
        }

        sw.Close();
        //Debug.Log("file closed");

        DrawConnections();
    }

    private void StarFile() {
        if (!File.Exists("Assets\\Logs\\Stars.txt")) {
            File.Delete("Assets\\Logs\\Stars.txt");
        }

        StreamWriter sw = File.CreateText("Assets\\Logs\\Stars.txt");
        foreach (Star star in starList) {
            sw.WriteLine($"Star {star.ID}: ({star.transform.position.x}, {star.transform.position.y})");
        }
        sw.Close();
    }

    private void DrawConnections() {
        StreamReader sr = new StreamReader(filePath);
        foreach (string line in File.ReadLines(filePath)) {
            string idStr1 = string.Empty;
            string idStr2 = string.Empty;
            bool dashFound = false;
            foreach (char c in line) {

                if (c == '-') {
                    dashFound = true;
                    continue;
                }

                if (!dashFound) idStr1 += c;
                else idStr2 += c;
            }

            int id1 = StrToInt(idStr1);
            int id2 = StrToInt(idStr2);

            Vector3 end1 = starList[id1 - 1].transform.position - new Vector3(0, 0, 0.1f);
            Vector3 end2 = starList[id2 - 1].transform.position - new Vector3(0, 0, 0.1f);

            GameObject lineObj = Instantiate(linePrefab, lineParent);
            lineObj.name = line;

            LineRenderer lr = lineObj.GetComponent<LineRenderer>();
            lr.SetPosition(0, end1);
            lr.SetPosition(1, end2);
            lineObj.GetComponent<StarLink>().CreateLink(starList[id1 - 1], starList[id2 - 1]);
        }
        sr.Close();
    }

    private int StrToInt(string str) {
        return Convert.ToInt32(str);
    }
}
