using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    [Header("Music")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private List<MusicData> musicDatas;

    [Header("SFX")]
    [SerializeField] private AudioSource soundSource;
    [SerializeField] private List<SoundData> soundDatas;

    public static AudioManager Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(Instance);
        }
        
    }

    [Serializable]
    public struct MusicData
    {
        public MusicType Type;
        public List<AudioClip> Clips;

        private AudioClip GetRandomAudioClip()
        {
            if (Clips.Count == 0)
            {
                return null;
            }
            return Clips[UnityEngine.Random.Range(0, Clips.Count)];
        }
    }

    [Serializable]
    public struct SoundData
    {
        public SoundType Type;
        public List<AudioClip> Clips;

        public AudioClip GetRandomAudioClip()
        {
            if (Clips.Count == 0)
            {
                return null;
            }
            return Clips[UnityEngine.Random.Range(0, Clips.Count)];
        }
    }

    public enum SoundType
    {
        NormalTap,
        Shooting,
        Transition,
    }    

    public enum MusicType
    {
        Gameplay,
    }
}
