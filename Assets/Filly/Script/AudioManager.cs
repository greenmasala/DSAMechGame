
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

    [SerializeField] private AudioMixerGroup masterGroup;

    private const string MASTER_PARAM = "MasterVolume";
    private const string MASTER_SAVE_KEY = "MasterVolume";

    private SoundType? currentLoopSound;

    // MASTER VOLUME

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
        if (sfxSource != null)
            sfxSource.outputAudioMixerGroup = masterGroup;

        if (loopSource != null)
            loopSource.outputAudioMixerGroup = masterGroup;

        if (musicSource != null)
            musicSource.outputAudioMixerGroup = masterGroup;

        if (uiSource != null)
            uiSource.outputAudioMixerGroup = masterGroup;

        LoadMasterVolume();
    }

    private void LoadMasterVolume()
    {
        float savedVolume = PlayerPrefs.GetFloat(MASTER_SAVE_KEY, 1f);
        SetMasterVolume(savedVolume);
    }

    // ONE SHOT SFX

    public void PlayOneShotSFX(SoundType type)
    {
        Sound sound = soundDatabase.GetSound(type);

        if (sound == null || sound.clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(sound.clip, sound.volume);
    }

    public void PlayOneShotUI(SoundType type)
    {
        Sound sound = soundDatabase.GetSound(type);

        if (sound == null || sound.clip == null || uiSource == null)
            return;

        uiSource.PlayOneShot(sound.clip, sound.volume);
    }

    // 3D ONE SHOT SFX

    public void PlayOneShot3DSFX(SoundType type, AudioSource enemySource)
    {
        Sound sound = soundDatabase.GetSound(type);

        if (sound == null || sound.clip == null || enemySource == null)
            return;

        enemySource.outputAudioMixerGroup = masterGroup;

        enemySource.spatialBlend = 1f;
        enemySource.rolloffMode = AudioRolloffMode.Logarithmic;
        enemySource.minDistance = sound.minDistance;
        enemySource.maxDistance = sound.maxDistance;

        enemySource.PlayOneShot(sound.clip, sound.volume);
    }

    // LOOP SFX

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

        source.outputAudioMixerGroup = masterGroup;
        source.clip = sound.clip;
        source.volume = sound.volume;
        source.loop = true;
        source.spatialBlend = 0f;

        source.Play();
    }

    // 3D LOOP SFX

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

        enemySource.outputAudioMixerGroup = masterGroup;
        enemySource.clip = sound.clip;
        enemySource.volume = sound.volume;
        enemySource.loop = true;
        enemySource.spatialBlend = 1f;
        enemySource.rolloffMode = AudioRolloffMode.Logarithmic;
        enemySource.minDistance = sound.minDistance;
        enemySource.maxDistance = sound.maxDistance;

        enemySource.Play();
    }

    // STOP LOOP

    public void StopLoopSFX(AudioSource source)
    {
        if (source == null)
            return;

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

    // 3D SOUND AT POSITION

    public void PlaySFXAtPosition(SoundType type, Vector3 position)
    {
        Sound sound = soundDatabase.GetSound(type);

        if (sound == null || sound.clip == null)
            return;

        GameObject temp = new GameObject("TempAudio");
        temp.transform.position = position;

        AudioSource source = temp.AddComponent<AudioSource>();

        source.outputAudioMixerGroup = masterGroup;
        source.spatialBlend = 1f;
        source.minDistance = sound.minDistance;
        source.maxDistance = sound.maxDistance;
        source.rolloffMode = AudioRolloffMode.Logarithmic;

        source.PlayOneShot(sound.clip, sound.volume);

        Destroy(temp, sound.clip.length);
    }
}
