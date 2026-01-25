using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    private int inScenePauseCount = 0;
    private int crossScenePauseCount = 0;

    public static TimeManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void RequestInScenePause()
    {
        inScenePauseCount++;
        UpdateTimeScale();
    }    

    public void ReleaseInScenePause()
    {
        inScenePauseCount = Mathf.Max(0, inScenePauseCount - 1);
        UpdateTimeScale();
    }

    public void ReleaseAllInScenePauses()
    {
        inScenePauseCount = 0;
        UpdateTimeScale();
    }

    public void RequestCrossScenePause()
    {
        crossScenePauseCount++;
        UpdateTimeScale();
    }

    public void ReleaseCrossScenePause()
    {
        crossScenePauseCount = Mathf.Max(0, crossScenePauseCount - 1);
        UpdateTimeScale();
    }

    public void UpdateTimeScale()
    {
        if (inScenePauseCount > 0 || crossScenePauseCount > 0)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }
}
