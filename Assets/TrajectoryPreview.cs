using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrajectoryPreview : MonoBehaviour
{
    private ParticleSystem ps;
    private ParticleSystem.Particle[] particles;

    private int dotCount = 20;
    [SerializeField] private float timeStep = 0.1f;
    [SerializeField] private Transform pointerCenterTransform;
    private Vector3 startPos;

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        particles = new ParticleSystem.Particle[dotCount];
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        //if (!ps.isPlaying)
        //{
        //    ps.Play();
        //    ps.Simulate(0, true, true); // Force particle system to initialize immediately
        //}
        startPos = pointerCenterTransform.position;

    }

    public void ShowTrajectory(Vector3 launchVelocity)
    {

        for (int i =0; i < dotCount; i++)
        {
            float t = i * timeStep;
            Vector3 pos = startPos + launchVelocity * t + 0.5f * Physics.gravity * t * t;

            particles[i].position = pos;
            particles[i].startSize = 0.2f;
            particles[i].startColor = Color.red;
            particles[i].remainingLifetime = 1f;
        }
        ps.SetParticles(particles, dotCount);

    }

    public void ClearTrajectory()
    {
        ps.Clear();
    }
}
