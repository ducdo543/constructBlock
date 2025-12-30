using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LimitedUseSO", menuName = "ScriptableObjects/LimitedUseSO", order = 1)]
public class LimitedUseSO : ScriptableObject
{
    // actually we should use PlayerPrefs to get and save the number of uses remain,
    // but for simplicity, we just store it in this SO for now.
    [SerializeField] private int totalLimitedUses = 3;
    private int numberOfLimitedUsesRemain;

    private void Awake()
    {
        // Initialize number of uses remain
        numberOfLimitedUsesRemain = totalLimitedUses;
    }

    public int GetNumberOfLimitedUsesRemain()
    {
        return numberOfLimitedUsesRemain;
    }

    public void Consume()
    {
        numberOfLimitedUsesRemain = Mathf.Max(0, numberOfLimitedUsesRemain - 1);
    }

}

