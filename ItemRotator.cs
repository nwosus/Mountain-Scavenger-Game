using UnityEngine;
using System.Collections;

public class Rotator : MonoBehaviour
{
    private Vector3 startPos;
    public float floatAmplitude = 0.5f; // height of the float
    public float floatFrequency = 1f;   // speed of the float

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Rotation
        transform.Rotate(new Vector3(15, 30, 45) * Time.deltaTime);

        // Floating effect
        float yOffset = Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = startPos + new Vector3(0f, yOffset, 0f);
    }
}