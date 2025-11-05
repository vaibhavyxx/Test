using UnityEngine;

public class BallWallColision : MonoBehaviour
{
    [SerializeField] GameObject wall;
    [SerializeField] Move move;
    float halfWidth;
    float halfHeight;
    float x;
    float z;
    float actualRadius;
    bool collided = false;
    public float e = 1.0f;
    Vector3 normal = Vector3.zero;
    Vector3 flipNormals = Vector3.zero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        halfWidth = wall.transform.localScale.x * 0.5f;
        halfHeight = wall.transform.localScale.z * 0.5f;
        x = wall.transform.localPosition.x;
        z = wall.transform.localPosition.z;
        actualRadius = 0.5f * transform.localScale.x;
        Debug.Log("ball's radius: " + actualRadius);
    }
    float closeX = 0;
    float closeZ = 0;
    // Update is called once per frame
    void FixedUpdate()
    {
        closeX = this.transform.position.x;
        closeZ = this.transform.position.z;

        if (this.transform.position.x > x - halfWidth)
            //normal = Vector3.left;
            closeX = x + halfWidth;
        else if (this.transform.position.x < x + halfWidth)
            closeX = x - halfWidth;
            normal = Vector3.right;
        if (this.transform.position.z > z + halfHeight)
            closeZ = z + halfHeight;

        else if (this.transform.position.z < z - halfHeight)
            closeZ = z - halfHeight;

        float distX = closeX - this.transform.position.x;
        float distZ = closeZ - this.transform.position.z;
        
        float distanceSq = Mathf.Pow((distX* distX)+ (distZ* distZ), 2);
        normal = new Vector3(closeX, 0, closeZ).normalized;
        flipNormals = Vector3.Dot(normal, move.initialVelocity) * normal;

        Debug.Log("close axis: " + normal+", flip normals: "+ flipNormals);
        if(distanceSq < (actualRadius * actualRadius))
        {
            if (collided) return;
            move.initialVelocity = move.finalVelocity;
            move.finalVelocity = Vector3.zero;  //resets back
            move.finalVelocity = - e * move.initialVelocity;
            move.finalMomentum = move.mass * move.finalVelocity;
            Debug.Log("final velocity after collision: " + move.finalVelocity + ", momentum: " + move.finalMomentum);

            //move.finalVelocity = -e * move.initialVelocity;// - (1+e) * flipNormals;
            //move.finalMomentum = move.mass * move.finalVelocity;

            collided = true;
        }
        else
        {
            collided = false;   
        }
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        //Gizmos.DrawWireCube(wall.transform.position, wall.transform.localScale);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position,actualRadius);

        Gizmos.DrawLine(new Vector3(x + halfWidth,0, z+ halfHeight), new Vector3(x + halfWidth, 0,  z-halfHeight));
        Gizmos.DrawLine(new Vector3(x - halfWidth, 0, z + halfHeight), new Vector3(x - halfWidth, 0, z - halfHeight));
        Gizmos.DrawLine(new Vector3(x - halfWidth, 0, z + halfHeight), new Vector3(x - halfWidth, 0, z + halfHeight));
        Gizmos.DrawLine(new Vector3(x - halfWidth, 0, z - halfHeight), new Vector3(x - halfWidth, 0, z - halfHeight));


        Gizmos.DrawLine(this.transform.position, new Vector3(closeX, 0, closeZ));
        Gizmos.color = Color.yellow;
        //Gizmos.DrawLine(this.transform.position, move.finalVelocity);
    }

}
