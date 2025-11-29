using UnityEngine;

public class AudioManager : MonoBehaviour
{
    //public AudioClip bgm;
    //public float musicVolume = .5f;

    public AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //audioSource.PlayOneShot(bgm,musicVolume);
    }

    public void PlaySound(AudioClip sound)
    {
        audioSource.Stop();
        audioSource.PlayOneShot(sound);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
