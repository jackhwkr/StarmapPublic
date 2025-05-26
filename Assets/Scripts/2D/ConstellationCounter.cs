using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Linq;

public class ConstellationCounter : MonoBehaviour
{
    List<Star> starList;
    List<List<Star>> constellations;
    List<bool> checklist;
    List<Vector3> midpointList;

    public void ActivateThis(List<Star> sl) {
        starList = sl;
        StartCoroutine(CStarMaster());
    }

    private IEnumerator CStarMaster() {
        constellations = new();
        checklist = new();
        for (int i = 0; i < starList.Count; i++) {
            checklist.Add(false);
        }

        while (!IsDone()) {
            constellations.Add(CheckStar(starList[FindFirstUnsearchedNode()]));
            yield return null;
        }
        if (constellations.Count > 1 && false) { //maybe just delete everything in here
            midpointList = GetConstellationMidpoints();
            LinkConstellations();
        } else {
            WriteToFile();
        }
    }

    private List<Star> CheckStar(Star starterStar) {
        Star star;
        List<Star> constellation = new() { starterStar };

        bool endReached = false;

        star = starterStar;

        while (endReached == false) {
            foreach (Star cStar in star.ConnectedStars) {
                if (!constellation.Contains(cStar)) {
                    constellation.Add(cStar);
                }
            }
            checklist[star.ID - 1] = true;

            //Check if all routes have been checked
            bool unsearchedNodeFound = false;
            foreach (Star cStar in constellation) {
                unsearchedNodeFound = !checklist[cStar.ID - 1] || unsearchedNodeFound;
            }

            if (!unsearchedNodeFound) {
                endReached = true;
            } else {
                foreach (Star cStar in constellation) {
                    if (!checklist[cStar.ID - 1]) {
                        star = cStar;
                        break;
                    }
                }
            }
        }

        List<Star> constellationSorted = constellation.OrderBy(o => o.ID).ToList();
        return constellationSorted;
    }

    bool IsDone() {
        foreach (bool b in checklist) {
            if (!b) return false;
        }
        return true;
    }

    int FindFirstUnsearchedNode() {
        for (int i = 0; i < checklist.Count; i++) {
            if (!checklist[i]) return i;
        }
        return -1;
    }

    private void WriteToFile() {
        string path = "Assets\\Logs\\Constellations.txt";
        if (!File.Exists(path)) {
            File.Delete(path);
        }

        StreamWriter sw = File.CreateText(path);
        int it = 1;
        foreach (List<Star> constellation in constellations) {
            sw.WriteLine($"Constellation {it}: {{");
            foreach (Star star in constellation) {
                sw.WriteLine($" > {star.ID}");
            }
            sw.WriteLine("}");
            if (midpointList != null) {
                sw.WriteLine($"Midpoint = ({midpointList[it - 1].x}, {midpointList[it - 1].y})");
            }
            sw.WriteLine();
            it++;
        }
        sw.Close();

        GetComponent<ConnectTxt>().WriteFile(starList);
    }

    private List<Vector3> GetConstellationMidpoints() {
        List<Vector3> constellationMidpoints = new();

        foreach (List<Star> constellation in constellations) {
            Vector3 midpoint = Vector3.zero;
            foreach (Star star in constellation) {
                midpoint += star.transform.position;
            }
            midpoint /= constellation.Count;
            constellationMidpoints.Add(midpoint);
        }
        return constellationMidpoints;
    }

    public void LinkConstellations() {
        List<float> constellationDistances = new();
        for (int i = 0; i < midpointList.Count; i++) {
            constellationDistances.Add(Vector3.Distance(midpointList[0], midpointList[i]));
        }

        List<float> constellationDistancesSorted = constellationDistances;
        constellationDistancesSorted.Sort();

        int selectedConstellation = 0;
        for (int i = 0; i < constellationDistances.Count; i++) {
            if (constellationDistances[i] == constellationDistancesSorted[1]) {
                selectedConstellation = i;
                break;
            }
        }

        Star target1 = constellations[0][0];
        Star target2 = constellations[selectedConstellation][0];
        float targetDists = Vector3.Distance(target1.transform.position, target2.transform.position);

        for (int i = 0; i < constellations[0].Count; i++) {
            for (int j = 0; j < constellations[selectedConstellation].Count; j++) {
                Star iStar = constellations[0][i];
                Star jStar = constellations[selectedConstellation][j];
                if (Vector3.Distance(iStar.transform.position, jStar.transform.position) < targetDists) {
                    target1 = iStar;
                    target2 = jStar;
                    targetDists = Vector3.Distance(iStar.transform.position, jStar.transform.position);
                }
            }
        }

        target1.AddConnection(target2);
        target2.AddConnection(target1);

        StartCoroutine(CStarMaster());
    }
}
