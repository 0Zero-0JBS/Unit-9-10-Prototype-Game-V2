using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Mixers")]
    public AudioMixer audioMixer;
    public AudioMixerGroup musicMixerGroup;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Sound Effect Systems")]
    [SerializeField] private int sfxPoolSize = 20;
    private AudioSource[] sfxPool;

    [Header("Background Music")]
    public AudioClip mainMenuMusic;
    public AudioClip gameMusic;

    [Header("Button Sounds")]
    public AudioClip buttonPress;
    public AudioClip attackButtonPress;
    public AudioClip dashButtonPress;

    [Header("Game Sound Effects")]
    public AudioClip scorePointsSound;
    public AudioClip gameOverSound;

    [Header("Project Wide Audio Settings")]
    [Range(0f, 1f)] public float projectSfxVolume = 0.8f;
    [Range(0f, 1f)] public float projectMusicVolume = 0.5f;

    [Header("Music Scaling")]
    public bool dynamicMusicSpeedScaling = false;
    [SerializeField] private float minMusicPitch = 1.0f;
    [SerializeField] private float maxMusicPitch = 1.25f;
    [SerializeField] private float pitchTransitionSpeed = 2.0f;
    private float targetMusicPitch = 1.0f;

    private static float savedMainMenuMusicTime = 0f;
    private static float savedGameMusicTime = 0f;
    private Coroutine musicFadeCoroutine;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(transform.root.gameObject);
            InitializePool();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(transform.root.gameObject);
            return;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (musicSource != null)
        {
            if (dynamicMusicSpeedScaling && musicSource.isPlaying)
            {
                musicSource.pitch = Mathf.MoveTowards(musicSource.pitch, targetMusicPitch, pitchTransitionSpeed * Time.deltaTime);
            }
            else
            {
                musicSource.pitch = 1.0f;
            }
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SaveMusicProgress(SceneManager.GetActiveScene().name);
        }
    }

    private void SaveMusicProgress(string currentSceneName)
    {
        if (musicSource == null || !musicSource.isPlaying) return;

        if ((currentSceneName == "MainMenuScene") && musicSource.clip == mainMenuMusic)
        {
            savedMainMenuMusicTime = musicSource.time;
        }
        else if (currentSceneName == "GameScene" && musicSource.clip == gameMusic)
        {
            savedGameMusicTime = musicSource.time;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        string activeScene = scene.name;

        if (musicSource == null) return;

        musicSource.loop = true;
        musicSource.playOnAwake = false;

        if (activeScene == "GameScene")
        {
            if (musicSource.clip == mainMenuMusic && musicSource.isPlaying)
            {
                savedMainMenuMusicTime = musicSource.time;
            }

            musicSource.Stop();
            musicSource.clip = gameMusic;
            musicSource.volume = projectMusicVolume;

            if (gameMusic != null)
            {
                if (savedGameMusicTime > 0f && savedGameMusicTime < gameMusic.length)
                {
                    musicSource.time = savedGameMusicTime;
                }
                musicSource.Play();
            }
        }
        else if (activeScene == "MainMenuScene")
        {
            if (musicSource.clip == mainMenuMusic && musicSource.isPlaying)
            {
                return;
            }

            if (musicSource.clip == gameMusic && musicSource.isPlaying)
            {
                savedGameMusicTime = musicSource.time;
            }

            musicSource.Stop();
            musicSource.clip = mainMenuMusic;
            musicSource.volume = projectMusicVolume;

            if (mainMenuMusic != null)
            {
                if (savedMainMenuMusicTime > 0f && savedMainMenuMusicTime < mainMenuMusic.length)
                {
                    musicSource.time = savedMainMenuMusicTime;
                }
                musicSource.Play();
            }
        }
    }

    public void SetMusicIntensity(float normalizedIntensity)
    {
        targetMusicPitch = Mathf.Lerp(minMusicPitch, maxMusicPitch, Mathf.Clamp01(normalizedIntensity));
    }

    public void ResetAllMemory()
    {
        savedGameMusicTime = 0f;
        savedMainMenuMusicTime = 0f;
    }

    private void InitializePool()
    {
        UnityEngine.Audio.AudioMixerGroup[] sfxGroups = audioMixer != null ? audioMixer.FindMatchingGroups("SFXVol") : null;
        UnityEngine.Audio.AudioMixerGroup targetGroup = (sfxGroups != null && sfxGroups.Length > 0) ? sfxGroups[0] : null;

        if (audioMixer != null && musicMixerGroup != null)
        {
            musicSource.outputAudioMixerGroup = musicMixerGroup;
        }
        else if (audioMixer != null)
        {
            AudioMixerGroup[] musicGroups = audioMixer.FindMatchingGroups("MusicVol");
            if (musicGroups.Length > 0) musicSource.outputAudioMixerGroup = musicGroups[0];
        }

        sfxPool = new AudioSource[sfxPoolSize];
        for (int i = 0; i < sfxPoolSize; i++)
        {
            GameObject poolObj = new GameObject($"SFX_Pool_Source_{i}");
            poolObj.transform.SetParent(transform);

            AudioSource source = poolObj.AddComponent<AudioSource>();
            source.ignoreListenerPause = true;
            if (targetGroup != null) source.outputAudioMixerGroup = targetGroup;

            source.volume = projectSfxVolume;
            sfxPool[i] = source;
        }
    }

    private AudioSource GetAudioSource()
    {
        AudioSource oldestSource = sfxPool[0];
        float maxTime = 0f;

        for (int i = 0; i < sfxPool.Length; i++)
        {
            if (sfxPool[i] == null) continue;

            if (!sfxPool[i].isPlaying) return sfxPool[i];

            if (sfxPool[i].time > maxTime)
            {
                maxTime = sfxPool[i].time;
                oldestSource = sfxPool[i];
            }
        }

        oldestSource.Stop();
        return oldestSource;
    }

    private IEnumerator MusicFadeRoutine(AudioClip newClip, float duration)
    {
        float startVolume = musicSource.volume;

        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            musicSource.volume = Mathf.Lerp(startVolume, 0f, t / duration);
            yield return null;
        }

        musicSource.volume = 0f;
        musicSource.clip = newClip;

        if (newClip != null)
        {
            musicSource.Play();

            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
            {
                musicSource.volume = Mathf.Lerp(0f, projectMusicVolume, t / duration);
                yield return null;
            }
            musicSource.volume = projectMusicVolume;
        }
        else
        {
            musicSource.Stop();
        }

        musicFadeCoroutine = null;
    }

    public void TransitionToMusic(AudioClip newTrack, float fadeDuration = 1.0f)
    {
        if (musicSource == null) return;
        if (musicSource.clip == newTrack && musicSource.isPlaying) return;

        if (musicFadeCoroutine != null) StopCoroutine(musicFadeCoroutine);
        musicFadeCoroutine = StartCoroutine(MusicFadeRoutine(newTrack, fadeDuration));
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;

        AudioSource source = GetAudioSource();
        if (source != null)
        {
            source.pitch = 1.0f;
            source.clip = clip;
            source.volume = projectSfxVolume;
            source.Play();
        }
    }

    public void PlaySFXWithPitch(AudioClip clip, float minPitch = 0.85f, float maxPitch = 1.15f)
    {
        if (clip == null) return;

        AudioSource source = GetAudioSource();
        if (source != null)
        {
            source.clip = clip;
            source.volume = projectSfxVolume;
            source.pitch = Random.Range(minPitch, maxPitch);
            source.Play();
        }
    }

    public void PlayScorePointsSound() => PlaySFXWithPitch(scorePointsSound, 0.95f, 1.05f);
    public void PlayGameOverSound() => PlaySFXWithPitch(gameOverSound, 1f, 1.4f);
    public void PlayButtonPressSound() => PlaySFX(buttonPress);
    public void PlayAttackSound() => PlaySFXWithPitch(attackButtonPress, 0.9f, 1.1f);
    public void PlayDashSound() => PlaySFXWithPitch(dashButtonPress, 0.95f, 1.05f);
}
