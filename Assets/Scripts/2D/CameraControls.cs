using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControls : MonoBehaviour
{
    private void FixedUpdate() {
        Vector3 transformBuffer = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) {
            transformBuffer += new Vector3(0, 0.5f, 0);
        }
        if (Input.GetKey(KeyCode.A)) {
            transformBuffer -= new Vector3(0.5f, 0, 0);
        }
        if (Input.GetKey(KeyCode.S)) {
            transformBuffer -= new Vector3(0, 0.5f, 0);
        }
        if (Input.GetKey(KeyCode.D)) {
            transformBuffer += new Vector3(0.5f, 0, 0);
        }

        if (Input.GetKey(KeyCode.LeftShift)) {
            transformBuffer *= 2;
        }

        Vector3 newPos = transform.position + transformBuffer;
        newPos.x = (newPos.x < -72-12) ? -72-12 : (newPos.x > 72+12) ? 72+12 : newPos.x;
        newPos.y = (newPos.y < -65-9) ? -65-9 : (newPos.y > 65+9) ? 65+9 : newPos.y;
        transform.position = newPos;

        if (Input.GetKey(KeyCode.Escape)) {
            Application.Quit();
        }
    }
}
