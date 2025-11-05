using System.Collections.Generic;
using UnityEngine;

public class ApplyMomentum : MonoBehaviour
{
    List<GameObject> balls = new List<GameObject>();
    //[SerializeField] GameObject ballA;
    //[SerializeField] GameObject ballB;
    [SerializeField] GameObject wall;   //test
    ApplyForce applyForceBallA, applyForceBallB;
    Vector3 normalizedActionOfLine;
    Vector3 impulse =  Vector3.zero;
    public float coefficientOfResitution = 0.0f;
    public float threshold = 0.0f;
    const float radius = 0.5f;

    private void Start()
    {
       
        //applyForceBallA = ballA.GetComponent<ApplyForce>();
        //applyForceBallB = ballB.GetComponent<ApplyForce>();
    }
    private void LateUpdate()
    {
        for(int i =0; i < balls.Count; i++)
        {
            GameObject ballA = balls[i];
            GameObject ballB = balls[(i+1)%balls.Count];
            applyForceBallA = ballA.GetComponent<ApplyForce>();
            applyForceBallB = ballB.GetComponent<ApplyForce>();

            Vector3 delta = (ballA.transform.position - ballB.transform.position);
            float distance = delta.magnitude;   //can affect frane rate

            /*if ((ballB.transform.position - wall.transform.position).magnitude < threshold)
                CushionCollision(ballB, applyForceBallB);
            */
            if (distance < (radius + radius))
            {
                Debug.Log("e: " + coefficientOfResitution);
                normalizedActionOfLine = delta;//ballB.transform.position - ballA.transform.position;
                //impulse = BallCollision(applyForceBallA.initialVelocity, applyForceBallB.initialVelocity);
                //FinalVelocities();
                BallCollision(applyForceBallA, applyForceBallB);
                applyForceBallA.collided = true;
                applyForceBallB.collided = true;
            }
        }
    }

    void BallCollision(ApplyForce applyA, ApplyForce applyB)
    {
        //Impulse = -m((u2.n)-(u1.n)).n
        // J = [-(u1-u2) (e+1)] . n/(1/m1+ 1/m2)
        //Vector3 u1 =  applyForceBallB.initialVelocity;
        //Vector3 u2 = applyForceBallA.initialVelocity;

        Vector3 delta = (applyB.initialVelocity - applyA.initialVelocity);
        float sumOfMasses = (1 / applyA.mass) + (1 / applyB.mass);
        float relVel = Vector3.Dot(delta, normalizedActionOfLine);
        if (relVel > 0)
        {
            float impulseMagnitude = -(1 + coefficientOfResitution) * relVel / sumOfMasses;
            impulse = impulseMagnitude * normalizedActionOfLine;
        }

        applyA.finalVelocity = applyA.initialVelocity + (impulse / applyA.mass);
        applyB.finalVelocity = applyB.initialVelocity - (impulse / applyB.mass);
        //return impulse;
    }

    void FinalVelocities(Vector3 u1, Vector3 u2, float m1)
    {
        //v1 = u1 + J.n/m 
        //v2 = u2 - J.n/m
        applyForceBallA.finalVelocity = applyForceBallA.initialVelocity + (impulse / applyForceBallA.mass) ;
        applyForceBallB.finalVelocity = applyForceBallB.initialVelocity - (impulse / applyForceBallB.mass);
    }

    void CushionCollision(GameObject ball, ApplyForce ballForce)
    {
        Vector3 wallFwdDirection = wall.transform.forward;
        float dotProduct = Vector3.Dot(ball.transform.position - wall.transform.position, wallFwdDirection);
        if(dotProduct >= 0)
        {
            ballForce.initialVelocity = ballForce.finalVelocity;    //swapping from ball-ball to ball-cushion velocities
            ballForce.initialMomentum = ballForce.initialVelocity * ballForce.mass;

            ballForce.finalVelocity = - (1 + coefficientOfResitution) * Vector3.Dot(ballForce.initialVelocity, wallFwdDirection)* wallFwdDirection;
                                      //-1* ballForce.initialVelocity; 
            ballForce.finalMomentum = ballForce.finalMomentum * ballForce.mass;
            //ball.transform.position += (radius - dotProduct) * wallFwdDirection;
        }
    }
}
