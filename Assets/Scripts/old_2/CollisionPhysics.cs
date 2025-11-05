using UnityEngine;

//Calculates collision detection between spheres
public class CollisionPhysics : MonoBehaviour
{
    [SerializeField] CollisionDetection collisionDetection;
    //[SerializeField] BallWallColision wallColision;
    public float coefficientOfRestitution = 1.0f;
    GameObject thisBall;
    GameObject otherBall;
    Move thisMove;
    Move otherMove;
    Vector3 impulse;

    void FixedUpdate()
    {
        if (!collisionDetection.detected) return;

        Debug.Log("collision between balls");
        impulse = BallBallImpulse();
        FinalVelocities();
    }

    Vector3 BallBallImpulse()
    {
        //Impulse = -m((u2.n)-(u1.n)).n
        // J = [-(u1-u2) (e+1)] . n/(1/m1+ 1/m2)
        thisBall = collisionDetection.ThisBall;
        otherBall = collisionDetection.OtherBall;
        Vector3 n = collisionDetection.NormalizedVector;
        thisMove = thisBall.GetComponent<Move>();
        otherMove = otherBall.GetComponent<Move>();
        Vector3 u1 = thisMove.initialVelocity;
        Vector3 u2 = otherMove.initialVelocity;

        Vector3 delta = (u2 - u1);
        float sumOfMasses = (1 / thisMove.mass) + (1 / otherMove.mass);
        float relVel = Vector3.Dot(delta, n);
        Debug.Log("dot product between difference of u2 and u1 with normal vector: "+ relVel);
        if (relVel > 0)
            return Vector3.zero;
       
        float impulseMagnitude = (1 + coefficientOfRestitution) * relVel / sumOfMasses;
        Vector3 impulse = impulseMagnitude * n;
        Debug.Log("impulse vector: "+  impulse);
        return impulse;
    }

    void FinalVelocities()
    {
        //v1 = u1 + J.n/m 
        //v2 = u2 - J.n/m
        Vector3 u1 = thisMove.initialVelocity;
        Vector3 u2 = otherMove.initialVelocity;

        Vector3 diff = impulse;

        //guessing
        thisMove.finalVelocity = u1 - (impulse.magnitude / thisMove.mass) * collisionDetection.NormalizedVector;
        otherMove.finalVelocity = u2 + (impulse.magnitude / otherMove.mass) * collisionDetection.NormalizedVector ;
    }
}
