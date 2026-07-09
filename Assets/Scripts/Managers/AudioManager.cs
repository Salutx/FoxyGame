using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip faseSource;

    public AudioClip gameOverSource;

    public AudioClip jumpSFX;
    public AudioClip collectSFX;
    public AudioClip damageSFX;
    public AudioClip deathSFX;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (faseSource != null)
        {
            musicSource.clip = faseSource;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlaySFX(string nome)
    {
        AudioClip clip = null;

        switch (nome)
        {
            case "jump": clip = jumpSFX; break;
            case "collect": clip = collectSFX; break;
            case "damage": clip = damageSFX; break;
            case "death": clip = deathSFX; break;
        }

        if (clip != null)
            sfxSource.PlayOneShot(clip);
    }

    public void PlayGameOverMusic()
    {
        if (gameOverSource != null)
        {
            musicSource.clip = gameOverSource;
            musicSource.loop = false;
            musicSource.Play();
        }
    }

    public void PlayFaseMusic()
    {
        if (faseSource != null)
        {
            musicSource.clip = faseSource;
            musicSource.loop = true;
            musicSource.Play();
        }
    }
}