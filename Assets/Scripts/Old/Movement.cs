
using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] ReadFile data;
    [SerializeField] GameObject body;
    Quaternion[] quats = new Quaternion[10];

    void Start()
    {
        Vector3[] axis = data.GetRotAxis;
        Vector3[] pos = data.GetPos;
        float[] angles = data.GetTheta;
        float[] time = data.GetTime;

        //Quat = ax * sin(theta/2), ay * sin(theta/2), az * sin(theta/2), cos(angle/2)
        //Converts Eular Angles into Quat
        for (int i = 0; i < quats.Length; i++)
        {
            float angle = data.GetTheta[i] * Mathf.PI / 180.0f;
            float qX = axis[i].x * Mathf.Sin(angle / 2.0f);
            float qY = axis[i].y * Mathf.Sin(angle / 2.0f);
            float qZ = axis[i].z * Mathf.Sin(angle / 2.0f);
            float qW = Mathf.Cos(angle / 2.0f);

            quats[i] = Quaternion.AngleAxis(angles[i], axis[i]);
            //Debug.Log("axis: " + axis[i] + ", angle(rad): " + angle + ", angle (deg): " + angles[i] + ",quat: " + quats[i]);
        }
    }

    Quaternion QuatAngle(Quaternion q1, Quaternion q2, float t)
    {
        float dot = Mathf.Clamp(q1.x * q2.x + q1.y * q2.y + q1.z * q2.z + q1.w * q2.w,
            -1.0f, 1.0f);

        //To find the shortest path
        //dot < 0 -> q1 and q2 are opposite directions
        //dot >0 -> q1 and q2 are in the same directions
        if (dot < 0)
        {
            q2 = new Quaternion(-q2.x, -q2.y, -q2.z, -q2.w);
            dot = -dot;
        }
        dot = Mathf.Clamp(dot, -1, 1); //ensures the value is unit 1

        //Values
        float theta = Mathf.Acos(dot);
        float sinTheta = Mathf.Sin(theta);

        float s1 = Mathf.Sin((1 - t) * theta) / sinTheta;
        float s2 = Mathf.Sin(t * theta) / sinTheta;

        //slerp (q1,q2,t) = q1.sin((1-t).theta)/sin(theta) + q2.sin(t.theta)/sin(theta)
        Quaternion result = new Quaternion(
            s1 * q1.x + s2 * q2.x,
            s1 * q1.y + s2 * q2.y,
            s1 * q1.z + s2 * q2.z,
            s1 * q1.w + s2 * q2.w
            );
        result.Normalize();
        return result;
    }

    Vector3 LerpObject(Vector3 from, Vector3 to, float t)
    {
        // a + (b-a_)*t
        return (from + (to - from) * t);
    }

    int currentSegment = 0;
    float segmentTime = 0.0f;
    void Update()
    {
        float segmentDuration = 1.0f;
        segmentTime += Time.deltaTime;
        float t = Mathf.Clamp01(segmentTime/segmentDuration);

        body.transform.rotation = QuatAngle(quats[currentSegment], quats[currentSegment + 1], t);
        body.transform.position = LerpObject(data.GetPos[currentSegment], data.GetPos[currentSegment + 1], t);

        if (segmentTime >= segmentDuration)
        {
            segmentTime = 0.0f;
            if (currentSegment < quats.Length - 2)
            {
                currentSegment++;
            }
        }
    }
}
