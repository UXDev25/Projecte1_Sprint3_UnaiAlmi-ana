using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class UIAudioPlayer : MonoBehaviour
{
    public static UIAudioPlayer Instance;
    private bool isPriorityAudioPlaying = false;

    // AUDIO CLIPS
    [Serializable]
    public struct NamedClip
    {
        public string name;
        public AudioClip clip;
    }

    public List<NamedClip> allUIClips = new();

    public static event Action<string> OnUIEvent;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

    }
    private void Start()
    {
        isPriorityAudioPlaying = false;
    }

    public static void UIEvent(string clipName) => OnUIEvent?.Invoke(clipName);

    private void OnEnable()
    {
        if (Instance != this) return;

        OnUIEvent += PlayClip;
        GameEvents.OnAllThingsSelected += SetPriorityAudio;
    }

    private void OnDisable()
    {
        OnUIEvent -= PlayClip;
        GameEvents.OnAllThingsSelected -= SetPriorityAudio;
    }

    private void PlayClip(string clipName) => AudioManager.Instance.PlaySound(FindNamedClip(clipName), priority: isPriorityAudioPlaying, priorityIndex: 1);

    private void SetPriorityAudio() => isPriorityAudioPlaying = true;

    private AudioClip FindNamedClip(string clipName)
    {
        for (int i = 0; i < allUIClips.Count; i++)
        {
            if (allUIClips[i].name == clipName) return allUIClips[i].clip;
        }
        return null;
    }
}
