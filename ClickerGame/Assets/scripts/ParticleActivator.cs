using UnityEngine;

public class ParticleActivator : MonoBehaviour
{
    public ParticleSystem particles;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayParticles()
    {
        particles.Play();
    }

    public void PlayParticlesOnFired()
    {
        if (FindAnyObjectByType<EmployeeManager>().justFired)
        {
            particles.Play();
        }
    }
    
}
