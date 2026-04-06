using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [Header("Music")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private List<MusicData> musicDatas;

    [Header("SFX")]
    [SerializeField] private AudioSource soundSource;
    [SerializeField] private List<SoundData> soundDatas;

    [Header("AudioMixer")]
    [SerializeField] private AudioMixer myMixer;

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

    private void Start()
    {
        PlayMusic(MusicType.Gameplay);
    }


    private void PlayMusic(MusicType type)
    {
        MusicData musicData = musicDatas.Find(m => m.Type == type);
        if (musicData.Clips.Count > 0)
        {
            musicSource.clip = musicData.GetRandomAudioClip();
            musicSource.Play();
        }

    }    

    public void PlaySound(SoundType type)
    {
        SoundData soundData = soundDatas.Find(s => s.Type == type);
        if (soundData.Clips.Count > 0)
        {
            soundSource.PlayOneShot(soundData.GetRandomAudioClip());
        }
    }

    public void SetMusicVolume(float volume)
    {
        myMixer.SetFloat("music", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void SetSFXVolume(float volume)
    {
        myMixer.SetFloat("sfx", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    [Serializable]
    public struct MusicData
    {
        public MusicType Type;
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
        ConfettiPop,
        Typing,
        Close,
        Lose,
    }    

    public enum MusicType
    {
        Gameplay,
    }
}
