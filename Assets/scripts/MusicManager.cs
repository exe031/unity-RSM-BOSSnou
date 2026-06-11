using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public AudioClip[] gameplaySongs;
    public AudioClip menuMusic;
    public AudioClip gameOverMusic;

    private AudioSource audioSource;
    private int currentSong = 0;
    private static MusicManager instance;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        audioSource = GetComponent<AudioSource>();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "Menu")
            PlayClip(menuMusic, loop: true);
        else if (sceneName == "Game Over" || sceneName == "Gameover2")
            PlayClip(gameOverMusic, loop: false);
        else
            PlayCurrentSong();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        string name = scene.name;

        if (name == "Menu")
        {
            PlayClip(menuMusic, loop: true);
        }
        else if (name == "Game Over" || name == "Gameover2")
        {
            PlayClip(gameOverMusic, loop: false);
        }
        else
        {
            if (!audioSource.isPlaying ||
                audioSource.clip == menuMusic ||
                audioSource.clip == gameOverMusic)
            {
                PlayCurrentSong();
            }
        }
    }

    void PlayClip(AudioClip clip, bool loop)
    {
        audioSource.loop = loop;
        audioSource.clip = clip;
        audioSource.Play();
    }

    void PlayCurrentSong()
    {
        if (gameplaySongs == null || gameplaySongs.Length == 0)
        {
            audioSource.Stop();
            return;
        }
        audioSource.loop = false;
        audioSource.clip = gameplaySongs[currentSong];
        audioSource.Play();
    }

    void Update()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (!audioSource.isPlaying && sceneName != "Menu"
            && sceneName != "Game Over" && sceneName != "Gameover2")
        {
            currentSong = (currentSong + 1) % gameplaySongs.Length;
            PlayCurrentSong();
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}