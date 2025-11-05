using UnityEngine;

public class Move : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] CollisionDetection collisionDetection;
    
    public Vector3 force = Vector3.zero;
    public Vector3 initialVelocity = Vector3.zero;
    public Vector3 finalVelocity = Vector3.zero;
    public Vector3 initialMomentum = Vector3.zero;
    public Vector3 finalMomentum = Vector3.zero;

    [Tooltip("Friction")]
    public float fSlidingConstant = 0.0f;
    public float fRollingConstant = 0.0f;
    public float gravity = 10.0f;

    [Tooltip("Mass")]
    public float mass = 1.0f;

    [Tooltip("Friction values should be between 0 to 1")]
    Vector3 slidingFrictionForce = Vector3.zero;
    Vector3 rollingFrictionForce = Vector3.zero;
    Vector3 frictionDirection = Vector3.zero;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Vector3 acceleration = force / mass; //(finalVelocity - initialVelocity)/Time.deltaTime;
        initialVelocity = force / mass * Time.deltaTime;
        frictionDirection = force.normalized * -1.0f;

        slidingFrictionForce = (fSlidingConstant * mass * gravity) * frictionDirection;
        rollingFrictionForce = (fRollingConstant * mass * gravity) * frictionDirection;
    }

    //F = ma = m * v /t 
    //p =f .t = mv
    void FixedUpdate()
    {
        //position: s(t+ delta t) = s(t) + v(t)delta(t)
        float deltaTime = Time.deltaTime;

        if(!collisionDetection.detected)
        {
            if(slidingFrictionForce.magnitude < force.magnitude)
            {
                Vector3 deltaForce = force + rollingFrictionForce;
                initialVelocity = (deltaForce / mass) * deltaTime;
                Vector3 distance = this.transform.position + initialVelocity * deltaTime;
                //p=f(t) delta t = f= m.a
                initialMomentum = initialVelocity * mass;
                //finalMomentum = finalVelocity * mass;
                rb.MovePosition(distance);
            }
        }
        else
        {
            //Debug.Log("Using final velocity, " + finalVelocity);
            //finalMomentum = finalVelocity * mass;
            rb.MovePosition(this.transform.position + finalVelocity * deltaTime);
        }
    }
}
