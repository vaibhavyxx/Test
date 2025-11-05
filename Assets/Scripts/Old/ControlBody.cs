using System;
using UnityEngine;

public class ControlBody : MonoBehaviour
{
    float startTime = 0f;
    public float period = 5.0f;
    public float speed = 5.0f;
    float rot = 18.0f;
    Vector3 rotationAxis = Vector3.up;
    [SerializeField] GameObject body;

    void Update()
    {
        float deltaTime = Time.deltaTime;
        startTime += deltaTime;

        if (startTime < period)
        {
            body.transform.position = transform.position + new Vector3(1, 1, 0) * speed * Time.deltaTime;
            body.transform.Rotate(rotationAxis * rot * deltaTime);
        }

    }
}
