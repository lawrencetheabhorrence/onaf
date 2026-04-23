using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundFXManager : MonoBehaviour
{
    public static SoundFXManager instance;
    [SerializeField] private AudioSource soundFXObject;
    [SerializeField] private AudioSource loopingAudioSource;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void PlaySoundFXClip(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.Play();

        float clipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, clipLength);
    }

        public void PlayLoopingSound(AudioClip audioClip, float volume)
    {
        // Stop existing loop if any
        if (loopingAudioSource != null)
        {
            Destroy(loopingAudioSource.gameObject);
        }

        loopingAudioSource = Instantiate(soundFXObject, Vector3.zero, Quaternion.identity);
        loopingAudioSource.clip = audioClip;
        loopingAudioSource.volume = volume;
        loopingAudioSource.loop = true;
        loopingAudioSource.Play();
    }
        public void StopSound()
    {
        if (soundFXObject != null)
        {
            Destroy(soundFXObject.gameObject);
        }
    }

    public void StopLoopingSound()
    {
        if (loopingAudioSource != null)
        {
            Destroy(loopingAudioSource.gameObject);
        }
    }

}
