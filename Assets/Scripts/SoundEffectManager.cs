using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundEffectManager : MonoBehaviour
{
    private static SoundEffectManager Instance;

    private static AudioSource audioSource;
    private static AudioSource randomPitchAudioSource;
    //private static AudioSource voiceAudioSource;
    private static SoundEffectLibrary soundEffectLibrary;

    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider bgmSlider;

    [SerializeField] private AudioMixer audioMixer;
    private static AudioMixerGroup bgmGroup;
    private static AudioMixerGroup sfxGroup;

    public float dBSFX = -5f;
    public float dBBGM = -5f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            AudioSource[] audioSources = GetComponents<AudioSource>();
            audioSource = audioSources[0];
            randomPitchAudioSource = audioSources[1];
            //voiceAudioSource = audioSources[2];
            soundEffectLibrary = GetComponent<SoundEffectLibrary>();

            bgmGroup = audioMixer.FindMatchingGroups("Background Music")[0];
            sfxGroup = audioMixer.FindMatchingGroups("Sound Effects")[0];
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        StartCoroutine(InitializeAudioMixers());
    }

    IEnumerator InitializeAudioMixers()
    {
        yield return new WaitForEndOfFrame();

        SetVolume("SFX", dBSFX);
        sfxSlider.value = Mathf.Pow(10f, dBSFX / 20f);
        sfxSlider.onValueChanged.AddListener(OnSFXSliderValueChanged);

        SetVolume("BGM", dBBGM);
        bgmSlider.value = Mathf.Pow(10f, dBBGM / 20f);
        bgmSlider.onValueChanged.AddListener(OnBGMSliderValueChanged);
    }

    public float GetVolume(string groupName)
    {
        switch (groupName)
        {
            case "SFX":
                if (sfxGroup.audioMixer.GetFloat("sfxVolume", out float sfxVolume))
                {
                    return sfxVolume;
                }
                else
                {
                    Debug.Log("No such exposed parameter");
                    return 0f;
                }
            case "BGM":
                if (bgmGroup.audioMixer.GetFloat("bgmVolume", out float bgmVolume))
                {
                    return bgmVolume;
                }
                else
                {
                    Debug.Log("No such exposed parameter");
                    return 0f;
                }
            default:
                return 0f;
        }
    }

    public static void Play(string soundName, bool randomPitch = false)
    {
        AudioClip audioClip = soundEffectLibrary.GetRandomClip(soundName);
        if (audioClip != null)
        {
            if (randomPitch)
            {
                randomPitchAudioSource.pitch = Random.Range(0.75f, 1.5f);
                randomPitchAudioSource.PlayOneShot(audioClip);
            }
            else
            {
                audioSource.PlayOneShot(audioClip);
            }
        }
    }

    //public static void PlayVoice(AudioClip audioClip, float pitch = 1f)
    //{
    //    if (audioClip)
    //    {
    //        voiceAudioSource.pitch = pitch;
    //        voiceAudioSource.PlayOneShot(audioClip);
    //    }
    //}

    public void SetVolume(string groupName, float volume)
    {
        switch (groupName)
        {
            case "SFX":
                sfxGroup.audioMixer.SetFloat("sfxVolume", volume);
                break;
            case "BGM":
                bgmGroup.audioMixer.SetFloat("bgmVolume", volume);
                break;
            default:
                Debug.Log("Audio group doesn't exist");
                break;
        }
    }

    public void OnSFXSliderValueChanged(float sliderValue)
    {
        float amplitude = Mathf.Clamp(sliderValue, 0.0001f, 1f);
        float dB = Mathf.Log10(amplitude) * 20f;
        SetVolume("SFX", dB);
    }

    public void OnBGMSliderValueChanged(float sliderValue)
    {
        float amplitude = Mathf.Clamp(sliderValue, 0.0001f, 1f);
        float dB = Mathf.Log10(amplitude) * 20f;
        SetVolume("BGM", dB);
    }
}
