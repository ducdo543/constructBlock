using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class ConfettiBinder : MonoBehaviour
{
    [Header("confetti")]
    private GameObject confettiLeft;
    private GameObject confettiRight;

    [Header("Target WinUI Controller")]
    public WinUIController winUIController;

    public void CheckOnValidate()
    {
        Camera cam = GameObject.FindGameObjectWithTag("UICamera")?.GetComponent<Camera>(); ;
        if (cam == null)
        {
            Debug.LogWarning($"[{name}] UICamera must contain confetties");
            return;
        }

        // Find confetti object right under UICamera
        List<ParticleSystem> ps = new List<ParticleSystem>();
        foreach (Transform child in cam.transform)
        {
            ParticleSystem p = child.GetComponent<ParticleSystem>();
            if (p != null)
            {
                ps.Add(p);
            }
        }


        if (ps.Count != 2)
        {
            Debug.Log(ps.Count);
            Debug.LogWarning($"[{name}] UICamera confetties' length does not match");
            confettiLeft = confettiRight = null;
            return;
        }

        confettiLeft = ps[0].gameObject;
        confettiRight = ps[1].gameObject;

        // Find WinUIController
        if (winUIController == null)
        {
            winUIController = GetComponent<WinUIController>();
        }
        // Bind confetti objects to WinUIController
        if (winUIController != null)
        {
            winUIController.confettiLeft = confettiLeft;
            winUIController.confettiRight = confettiRight;
        }
        else
        {
            Debug.LogWarning($"[{name}] WinUIController not found");
        }
    }
}
