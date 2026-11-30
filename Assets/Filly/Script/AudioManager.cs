using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Source")]
    public AudioSource sfxSource;
    public AudioSource loopSource;
    public AudioSource musicSource;
    public AudioSource uiSource;

    [Header("Sound Database")]
    public SoundDatabase soundDatabase;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer mainAudioMixer;
    private const string MASTER_PARAM = "MasterVolume";
    private const string MASTER_SAVE_KEY = "MasterVolume";

    private SoundType? currentLoopSound;

    public void SetMasterVolume(float value)
    {
        value = Mathf.Clamp01(value);

        float volumeDB = value <= 0.0001f
            ? -80f
            : Mathf.Log10(value) * 20f;

        mainAudioMixer.SetFloat(MASTER_PARAM, volumeDB);

        PlayerPrefs.SetFloat(MASTER_SAVE_KEY, value);
        PlayerPrefs.Save();
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        LoadMasterVolume();
    }

    private void LoadMasterVolume()
    {
        float savedVolume = PlayerPrefs.GetFloat(MASTER_SAVE_KEY, 1f);

        SetMasterVolume(savedVolume);
    }

    public void PlayOneShotSFX(SoundType type)
    {
        Sound sound = soundDatabase.GetSound(type);

        if (sound == null || sound.clip == null)
            return;

        sfxSource.PlayOneShot(sound.clip, sound.volume);
    }

    public void PlayOneShotUI(SoundType type)
    {
        Sound sound = soundDatabase.GetSound(type);

        if (sound == null || sound.clip == null)
            return;

        uiSource.PlayOneShot(sound.clip, sound.volume);
    }

    public void PlayOneShot3DSFX(SoundType type, AudioSource enemySource)
    {
        Sound sound = soundDatabase.GetSound(type);

        if (sound == null || sound.clip == null || enemySource == null)
            return;

        enemySource.spatialBlend = 1f;
        enemySource.rolloffMode = AudioRolloffMode.Logarithmic;
        enemySource.minDistance = sound.minDistance;
        enemySource.maxDistance = sound.maxDistance;

        enemySource.PlayOneShot(sound.clip, sound.volume);
    }

    public void PlayLoopSFX(SoundType type, AudioSource source)
    {
        if (source == null)
            return;

        Sound sound = soundDatabase.GetSound(type);

        if (sound == null || sound.clip == null)
            return;

        if (source.isPlaying && source.clip == sound.clip)
            return;

        source.Stop();
        source.clip = sound.clip;
        source.volume = sound.volume;
        source.loop = true;
        source.spatialBlend = 0f;
        source.Play();
    }

    public void PlayLoop3DSFX(SoundType type, AudioSource enemySource)
    {
        if (enemySource == null)
            return;

        Sound sound = soundDatabase.GetSound(type);

        if (sound == null || sound.clip == null)
            return;

        if (enemySource.isPlaying && enemySource.clip == sound.clip)
            return;

        enemySource.Stop();
        enemySource.clip = sound.clip;
        enemySource.volume = sound.volume;
        enemySource.loop = true;
        enemySource.spatialBlend = 1f;
        enemySource.rolloffMode = AudioRolloffMode.Logarithmic;
        enemySource.minDistance = sound.minDistance;
        enemySource.maxDistance = sound.maxDistance;
        enemySource.Play();
    }

    public void StopLoopSFX(AudioSource source)
    {
        if (source.isPlaying)
            source.Stop();
    }

    public void StopLoop3DSFX(AudioSource enemySource)
    {
        if (enemySource == null)
            return;

        enemySource.Stop();
        enemySource.clip = null;
        enemySource.loop = false;
    }

    public void PlaySFXAtPosition(SoundType type, Vector3 position)
    {
        Sound sound = soundDatabase.GetSound(type);

        if (sound == null || sound.clip == null)
            return;

        GameObject temp = new GameObject("TempAudio");
        temp.transform.position = position;

        AudioSource source = temp.AddComponent<AudioSource>();

        source.spatialBlend = 1f;
        source.minDistance = sound.minDistance;
        source.maxDistance = sound.maxDistance;
        source.rolloffMode = AudioRolloffMode.Logarithmic;

        source.PlayOneShot(sound.clip, sound.volume);

        Destroy(temp, sound.clip.length);
    }
}
