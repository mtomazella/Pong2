using System;
using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [SerializeField]
    private AudioSource musicSource;

    [SerializeField]
    private AudioSource sfxSource;

    [SerializeField]
    private AudioClip scoreSound;

    [SerializeField]
    private AudioClip collisionSound;

    [SerializeField]
    private AudioClip pickupSound;

    [SerializeField]
    private AudioClip timeupSound;

    [SerializeField]
    private AudioClip newBallSound;

    [SerializeField]
    private AudioClip genericExplosionSound;

    [SerializeField]
    private AudioClip backgroundMusic;

    [SerializeField]
    private AudioClip MenuMusic;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            PlayBackgroundMusic();
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (clip == null)
            return;
        sfxSource.PlayOneShot(clip, volume);
    }

    public void Collision()
    {
        sfxSource.PlayOneShot(collisionSound, 2f);
    }

    public void Score()
    {
        sfxSource.PlayOneShot(scoreSound);
    }

    public void Pickup()
    {
        sfxSource.PlayOneShot(pickupSound);
    }

    public void Timeup()
    {
        sfxSource.PlayOneShot(timeupSound);
    }

    public void NewBall()
    {
        sfxSource.PlayOneShot(newBallSound, 1.5f);
    }

    public void GenericExplosion()
    {
        sfxSource.PlayOneShot(genericExplosionSound, 1f);
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void PlayBackgroundMusic()
    {
        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayMenuMusic()
    {
        musicSource.clip = MenuMusic;
        musicSource.loop = true;
        musicSource.Play();
    }
}
