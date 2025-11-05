using UnityEngine;

public class CollisionNormal : MonoBehaviour
{
    [SerializeField] Rigidbody rb;

    private void Start()
    {
        // Add a random force to the rigidbody to get it moving
        rb.AddForce(100.0f, 5.0f, 0.0f);
    }
    void OnCollisionEnter(Collision other)
    {
        // Print how many points are colliding with this transform
        Debug.Log("Points colliding: " + other.contacts.Length);

        // Print the normal of the first point in the collision.
        Debug.Log("Normal of the first point: " + other.contacts[0].normal);

        // Draw a different colored ray for every normal in the collision
        foreach (var item in other.contacts)
        {
         //   Debug.DrawRay(item.point, item.normal * 100, Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f), 10f);
        }
    }
}
