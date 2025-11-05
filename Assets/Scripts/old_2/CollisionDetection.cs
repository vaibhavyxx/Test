using System.Collections.Generic;
using UnityEngine;

public class CollisionDetection : MonoBehaviour
{
    [SerializeField] List<Transform> ballTransforms = new List<Transform>();
    const float sphereRadius = 0.5f;    //default sphere radius in Unity
    List<float> ballRadii = new List<float>();
    int ballCount;
    Vector3 startPoint;
    Vector3 endPoint;
    Vector3 contactPoint;
    Vector3 normalizedLineOfAction;
    public bool detected = false;
    GameObject thisBall;
    GameObject otherBall;

    public GameObject ThisBall
    {
        get { return thisBall; }
    }

    public GameObject OtherBall
    {
        get { return otherBall; }
    }

    public Vector3 NormalizedVector
    {
        get { return normalizedLineOfAction; }
    }

    void Start()
    {
        for (int i = 0; i < ballTransforms.Count; i++)
        {
            ballRadii.Add(sphereRadius * ballTransforms[i].localScale.x); // Default radius if no collider
            //Debug.Log($"Ball {i} radius: {ballRadii[i]}");
        }
        ballCount = ballTransforms.Count;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        //Goes till second last item to avoid balls being overwritten
        for(int i=0; i < ballCount - 1; i++)
        {
            int nextIndex = (i + 1) % ballCount;

            Vector3 delta = (ballTransforms[i].position - ballTransforms[nextIndex].position);
            float distance = delta.magnitude;   //can affect frane rate
            
            if(distance < (ballRadii[i] + ballRadii[nextIndex])){
                //Debug.Log("Collision detected");
                thisBall = ballTransforms[i].gameObject;
                otherBall = ballTransforms[nextIndex].gameObject;
                startPoint = ballTransforms[i].position;
                endPoint = ballTransforms[nextIndex].position;
                contactPoint = this.transform.position;

                normalizedLineOfAction = (endPoint - startPoint).normalized;
                detected = true;
            }
            else
            {
                detected = false;
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 1f, 0f, 1.0f);
        Gizmos.DrawLine(startPoint, endPoint);
        //Gizmos.DrawLine(contactPoint, -contactPoint);
    }
}
