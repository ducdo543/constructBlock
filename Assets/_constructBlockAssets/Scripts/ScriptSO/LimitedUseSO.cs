using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LimitedUseSO", menuName = "ScriptableObjects/LimitedUseSO", order = 1)]
public class LimitedUseSO : ScriptableObject
{
    // actually we should use PlayerPrefs to get and save the number of uses remain,
    // but for simplicity, we just store it in this SO for now.
    [SerializeField] private int totalLimitedUses = 3;
    private int numberOfLimitedUsesRemain = -1;

    public int GetNumberOfLimitedUsesRemain()
    {
        // first time at Start(), numberOfLimitedUsesRemain = totalLimitedUses
        if (numberOfLimitedUsesRemain == -1)
        {
            numberOfLimitedUsesRemain = totalLimitedUses;
        }

        return numberOfLimitedUsesRemain;
    }

    internal void Consume()
    {
        numberOfLimitedUsesRemain = Mathf.Max(0, numberOfLimitedUsesRemain - 1);
    }

    internal void Plus()
    {
        numberOfLimitedUsesRemain = numberOfLimitedUsesRemain + 1;
    }

}

