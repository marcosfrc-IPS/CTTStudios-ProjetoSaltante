using UnityEngine;
using UnityEngine.Audio;

public class SetMixerOutput : MonoBehaviour
{
    [SerializeField] private AudioMixerGroup outputGroup;

    private void Awake()
    {
        foreach (AudioSource source in GetComponentsInChildren<AudioSource>(true))
        {
            source.outputAudioMixerGroup = outputGroup;
        }
    }
}