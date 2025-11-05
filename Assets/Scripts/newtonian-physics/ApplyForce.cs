using UnityEngine;

public class ApplyForce : MonoBehaviour
{
    [Tooltip("Velocities")]
    [SerializeField] public Vector3 initialVelocity = Vector3.zero;
    [SerializeField] public Vector3 finalVelocity = Vector3.zero;

    [Tooltip("Momentum")]
    [SerializeField] public Vector3 initialMomentum = Vector3.zero;
    [SerializeField] public Vector3 finalMomentum = Vector3.zero;

    [Tooltip("Force")]
    [SerializeField] public Vector3 impulse;
    [SerializeField] public Vector3 force;
    [SerializeField] public Vector3 acceleration;
    bool impulseApplied = false;
    public bool collided = false;
    public bool destroyItself = false;

    [Tooltip("Friction")]
    public float staticFriction = 0.0f;
    public float slidingFriction = 0.0f;
    public float rollingFriction = 0.0f;

    public Vector3 staticForce = Vector3.zero;
    public Vector3 slidingForce = Vector3.zero;
    public Vector3 rollingForce = Vector3.zero;

    public float mass = 1.0f;
    public float gravity = 10.0f;
    public float weight = 0.0f;
    public float lifetime = 10.0f;
    Vector3 left = new Vector3(-1, 0, 0);
    
    void Start()
    {
        finalVelocity = initialVelocity;
        weight = mass * gravity;

        //left *= transform.right;
        staticForce = staticFriction * weight * transform.right;
        finalMomentum = mass * initialMomentum;
        // acceleration = impulse / mass;
        if (!impulseApplied)
        {
            if (impulse.magnitude > staticForce.magnitude)
            {
                float t = Time.deltaTime;
                Vector3 netForce = impulse - slidingForce;
                Vector3 deltaV = (netForce * t) / mass;
                initialVelocity = deltaV;
                impulseApplied = true;
                initialMomentum = mass * initialVelocity;
            }
        }
        if(force.magnitude > staticForce.magnitude)
        {
            Vector3 net = force + impulse - slidingForce;
            Vector3 netV = (net * Time.deltaTime) / mass;
            initialVelocity = netV;
            initialMomentum = mass * initialVelocity;
        }
    }

    void LateUpdate()
    {

        staticForce = staticFriction * weight * transform.right;
        Vector3 left = new Vector3(-transform.right.x, transform.right.y, transform.right.z);
        slidingForce = slidingFriction * weight * left;

        if(!collided)
            this.transform.position += initialVelocity * Time.deltaTime;
        else
        {
            finalMomentum = mass * finalVelocity;
            this.transform.position += finalVelocity * Time.deltaTime;
        }

        if (destroyItself)
        {
            lifetime -= Time.deltaTime;
            if (lifetime <= 0)
            {
                OnDestroy();
            }
        }
    }

    public void OnDestroy()
    {
        Destroy(this.gameObject);
    }
}
