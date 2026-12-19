using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource effectSource;
    [SerializeField] private AudioClip backGroundMusic;
    [SerializeField] private AudioClip bossFightMusic;
    [SerializeField] private AudioClip shoot;
    [SerializeField] private AudioClip reload;
    [SerializeField] private AudioClip energy;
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
    public void PlayShootSound()
    {
        effectSource.PlayOneShot(shoot);
    }
    public void PlayReloadSound()
    {
        effectSource.PlayOneShot(reload);
    }
    public void PlayEnergySound()
    {
        effectSource.PlayOneShot(energy);
    }
    public void PlayBackGroundAudio()
    {
        musicSource.clip = backGroundMusic;
        musicSource.loop = true;
        musicSource.Play();
    }
    public void PlayBossAudio()
    {
        musicSource.Stop();
        musicSource.clip = bossFightMusic;
        musicSource.loop = true;
        musicSource.Play();
    }
    public void StopAllAudio()
    {
        musicSource.Stop();
        effectSource.Stop();
    }
}