using UnityEngine;

public class Audio_Manager : MonoBehaviour
{
    public static Audio_Manager instancia { get; private set; }

    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    //Ejemplos de posibles sonidos a reproducir
    public AudioClip menuMusic;
    public AudioClip gameMusic;
    public AudioClip ambienceMusic;
    public AudioClip buttonClick;
    public AudioClip voice1;
    public AudioClip voice2;
    public AudioClip voice3;
    public AudioClip voice4;

    //Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject); // elimina duplicados
            return;
        }
        instancia = this;
        DontDestroyOnLoad(this);
        /*
        musicSource.clip = menuMusic;
        musicSource.Play();
        */
    }

    void Update()
    {

    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
}