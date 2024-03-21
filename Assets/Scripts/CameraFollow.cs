using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform playerTransform;
    public Vector3 offset; // Typically, for 2D, Z offset is set to -10 if the camera is orthographic.

    void LateUpdate()
    {
        // Ensure the camera's Z position remains constant if you're using an offset.
        transform.position = new Vector3(playerTransform.position.x + offset.x, playerTransform.position.y + offset.y, offset.z);
    }
}
