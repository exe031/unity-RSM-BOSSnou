using UnityEngine;

public class VolumeManager : MonoBehaviour
{
    private static VolumeManager instance;

    void Awake()
    {
        if (instance != null) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
        AudioListener.volume = PlayerPrefs.GetFloat("volume", 1f);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("volume", value);
    }

    public float GetVolume()
    {
        return AudioListener.volume;
    }
}