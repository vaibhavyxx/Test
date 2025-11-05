using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class Particle : MonoBehaviour
{
    [Tooltip("Controls color")]
    [SerializeField] public Color meanColor;
    [SerializeField] public Color otherColor;
    [SerializeField] public Material material;
    [SerializeField] public float colorRate = 0.01f;

    [Tooltip("Controls shape")]
    [SerializeField] float meanScale = 1.0f;
    [SerializeField] float varienceScale = 0.02f;
    private void Start()
    {
        //material.SetColor("_BaseColor", meanColor);
        RandomizedSize();
    }
    void Update()
    {
    }

    
    public void RandomizedSize()
    {
        float delta = meanScale + (Random.Range(-varienceScale, varienceScale));
        this.transform.localScale = Vector3.one * delta;
    }

    public void ControlColor(Vector3 emitter, float radius)
    {
        Vector3 dist = emitter - this.transform.position;
        float difference = dist.magnitude;
        float ratio = Mathf.Clamp(difference / radius, 0.0f, 1.0f);
        Debug.Log("ratio: " + ratio);
        Color outputColor = Color.Lerp(otherColor, meanColor, ratio);
        material.SetColor("_BaseColor", outputColor);
    }

    public void ControlSize(Vector3 emitter, float radius)
    {
        Vector3 dist = emitter - this.transform.position;
        float difference = dist.magnitude;
        float ratio = Mathf.Clamp(radius / difference, 0.01f, 1.5f);
        this.transform.localScale = Vector3.one* ratio;

        //Color outputColor = Color.Lerp(otherColor, meanColor, ratio);
        //material.SetColor("_BaseColor", outputColor);
    }
}
