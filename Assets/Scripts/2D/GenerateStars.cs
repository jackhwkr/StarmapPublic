using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GenerateStars : MonoBehaviour
{
    [SerializeField, Range(0, 250)]
    int starCount;
    public int StarCount {  get { return starCount; } }

    [SerializeField]
    GameObject starPrefab;

    [SerializeField]
    Transform parentObj;

    List<RectInt> rectList = new List<RectInt>();
    List<Star> starList = new List<Star>();
    public List<Star> StarList { get { return starList; } }

    public void Generate() {
        transform.parent.GetChild(1).gameObject.SetActive(false);
        for (int i = 0; i < starCount; i++) {
            //Pick random X and Y coordinate
            int xCoord = Random.Range(-745, 745);
            int yCoord = Random.Range(-495, 495);
            Vector3 pos = new Vector3(xCoord, yCoord, 0);
            pos = transform.TransformPoint(pos);
            RectInt generatedRect = new RectInt(new Vector2Int((int)pos.x, (int)pos.y), new Vector2Int(10, 10));

            //Check if position from coordinates crossover with any rects
            bool reroll = false;
            foreach (RectInt j in rectList) {
                reroll = (j.Overlaps(generatedRect)) || reroll;
            }

            //Cancel and restart if overlap
            if (reroll) {
                i--;
                continue;
            }

            rectList.Add(generatedRect);
            GameObject star = Instantiate(starPrefab, pos, Quaternion.identity, parentObj);
            star.name = $"Star {i + 1}";
            starList.Add(star.GetComponent<Star>());
        }
        foreach (Star star in starList) {
            star.FindConnections(starList, 15f);
        }
        foreach (Star star in starList) {
            star.GetAccessibles();
        }
        StartCoroutine(NextFrame());        
    }

    IEnumerator NextFrame() {
        yield return null;
        //GetComponent<ConnectTxt>().WriteFile(starList);
        GetComponent<ConstellationCounter>().ActivateThis(starList);
    }
}
