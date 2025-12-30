using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    [Header("Audio Sources")]
    public AudioSource sfxSource;
    public AudioSource bgmSource;
    
    [Header("Volume Settings")]
    [Range(0f, 1f)] public float sfxVolume = 0.7f;
    [Range(0f, 1f)] public float bgmVolume = 0.5f;
    
    private Dictionary<string, AudioClip> soundEffects = new Dictionary<string, AudioClip>();
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Initialize()
    {
        // Create audio sources if not assigned
        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }
        
        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.playOnAwake = false;
            bgmSource.loop = true;
        }
        
        // Generate procedural sounds
        GenerateSounds();
    }
    
    void GenerateSounds()
    {
        // Simple procedural sound generation for placeholder sounds
        soundEffects["shoot"] = GenerateBeep(0.1f, 800f, 1200f);
        soundEffects["build"] = GenerateBeep(0.2f, 400f, 600f);
        soundEffects["select"] = GenerateBeep(0.1f, 500f, 500f);
        soundEffects["enemyDeath"] = GenerateBeep(0.15f, 300f, 100f);
        soundEffects["upgrade"] = GenerateBeep(0.3f, 400f, 800f);
        soundEffects["sell"] = GenerateBeep(0.2f, 600f, 400f);
        soundEffects["ability"] = GenerateBeep(0.4f, 500f, 1000f);
        soundEffects["tesla"] = GenerateNoise(0.15f);
        soundEffects["gameOver"] = GenerateBeep(0.5f, 400f, 200f);
        soundEffects["victory"] = GenerateBeep(0.5f, 400f, 800f);
        soundEffects["waveStart"] = GenerateBeep(0.3f, 500f, 700f);
    }
    
    AudioClip GenerateBeep(float duration, float startFreq, float endFreq)
    {
        int sampleRate = 44100;
        int samples = (int)(sampleRate * duration);
        float[] data = new float[samples];
        
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float freq = Mathf.Lerp(startFreq, endFreq, t);
            float envelope = 1f - t;  // Simple fade out
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * i / sampleRate) * envelope * 0.5f;
        }
        
        AudioClip clip = AudioClip.Create("beep", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
    
    AudioClip GenerateNoise(float duration)
    {
        int sampleRate = 44100;
        int samples = (int)(sampleRate * duration);
        float[] data = new float[samples];
        
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / samples;
            float envelope = 1f - t;
            data[i] = Random.Range(-1f, 1f) * envelope * 0.3f;
        }
        
        AudioClip clip = AudioClip.Create("noise", samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
    
    public void PlaySound(string soundName)
    {
        if (soundEffects.TryGetValue(soundName, out AudioClip clip))
        {
            sfxSource.PlayOneShot(clip, sfxVolume);
        }
    }
    
    public void PlayBGM(AudioClip bgm)
    {
        bgmSource.clip = bgm;
        bgmSource.volume = bgmVolume;
        bgmSource.Play();
    }
    
    public void StopBGM()
    {
        bgmSource.Stop();
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
    }
    
    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        bgmSource.volume = bgmVolume;
    }
}
