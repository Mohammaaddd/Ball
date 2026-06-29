using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource music;

    [SerializeField] AudioClip hitSound;
    [Range(0, 1)][SerializeField] float hitVolume;

    //[SerializeField] AudioClip menuSound;
    //[Range(0, 1)][SerializeField] float menuVolume;

    void Awake()
    {
        music = GetComponent<AudioSource>();
        // If no instance exists, make this the instance
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // If instance already exists, destroy this duplicate
            Destroy(gameObject);
            return;
        }
    }
    private void Start()
    {
        PlayMusic();
    }

    public void PlayMusic()
    {
        if (!music.isPlaying)
        {

            music.Play();
        }
    }

    public void PlayJumpSound()
    {
        AudioSource.PlayClipAtPoint(hitSound, Camera.main.transform.position, hitVolume);
    }

    //public void PlayMenuSound()
    //{
    //    AudioSource.PlayClipAtPoint(menuSound, Camera.main.transform.position, menuVolume);
    //}
}
