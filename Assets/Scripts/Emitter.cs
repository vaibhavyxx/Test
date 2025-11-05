using System.Collections.Generic;
using UnityEngine;

public class Emitter : MonoBehaviour
{
    public List<GameObject> particles = new List<GameObject>();
    public GameObject particle;

    //Count
    [Tooltip("Amount of particles")]
    public int meanParts = 5;
    public int variance = 1;
    public int nParts = 0;

    [Tooltip("Speed of particles")]
    public float meanSpeed = 5.0f;
    public float varianceSpeed = 3.0f;
    public float ejectionAngle = 0.262f;
    public float ejectionVarience = 0.005f;
    public float generationRadius = 0.004f;

    [Tooltip("Lifespan of particles")]
    public float varianceLifespan = 1.0f;
    public float meanLifespan = 10.0f;

    [Tooltip("Z index")]
    public float meanZ = 0.0f;
    public float varianceZ = 5.0f;

    public float radius = 1.0f;

    void Update()
    {
        //For generating a randomized number of particles with a specifified mean and variance
        nParts = (int)(meanParts + Random.Range(-1.0f, 1.0f) * variance);
        
        //Particle generation
        for (int i = 0; i < nParts; i++)
        {
            //This object's point is the center with a radius R
            //Get a point on the circle or inside (R.cos(theta), R.sin(theta))
            //Using the ejection angle (alpha), get the direction of the velocity
            //(sin(alpha), cos(alpha))* speed
            float z = meanZ + (Random.Range(-varianceZ, varianceZ));
            float initialSpeed = meanSpeed + Random.Range(0.0f, 1.0f) * varianceSpeed;
            float randomRadius = Random.Range(0.0f, generationRadius);      //range of radius for ejection
            float theta = Random.Range(0.0f, Mathf.PI * 2.0f);
            Vector3 generationPoint = this.transform.position +
                new Vector3(
                randomRadius * Mathf.Cos(theta),
                randomRadius * Mathf.Sin(theta));

            float ejectedAngle = ejectionAngle + Random.Range(-ejectionVarience, ejectionVarience);
            Vector3 ejectionVector = new Vector3(Mathf.Sin(ejectedAngle), Mathf.Cos(ejectedAngle)).normalized;

            GameObject tempParticle = Instantiate(particle, generationPoint, Quaternion.Euler(ejectionVector));
            ApplyForce applyForce = tempParticle.GetComponent<ApplyForce>();
            applyForce.initialVelocity = initialSpeed * ejectionVector;
            applyForce.lifetime = meanLifespan + (Random.Range(-varianceLifespan, varianceLifespan));
            
            //Particle matParticle = tempParticle.GetComponent<Particle>();
            //matParticle.RandomizedSize(this.transform.position);
            particles.Add(tempParticle);
        }
        particles.RemoveAll(item => item == null);

        for (int i = 0; i < particles.Count; i++)
        {
            particles[i].GetComponent<Particle>().ControlSize(this.transform.position, radius);
            //particles[i].GetComponent<Particle>().ControlColor(this.transform.position, radius);
            Renderer meshRenderer = particles[i].GetComponent<Renderer>();
            Material mat = meshRenderer.sharedMaterial;

            mat.SetVector("_Emitter", (this.transform.position));
            mat.SetVector("_Particle", particles[i].transform.position);
            mat.SetFloat("_Distance", radius);

        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(this.transform.position, radius);
    }
}
