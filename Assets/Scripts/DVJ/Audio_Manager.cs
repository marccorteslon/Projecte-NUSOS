using UnityEngine;
using UnityEngine.InputSystem;

public class Audio_Manager : MonoBehaviour
{
    public static Audio_Manager instancia { get; private set; }

    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    //Ejemplos de posibles sonidos a reproducir
    public AudioClip menuMusic;
    public AudioClip gameMusic;
    public AudioClip buttonClick;
    public AudioClip clickSound;
    public AudioClip correctAnswer;
    public AudioClip wrongAnswer;
    public AudioClip sliderSound;
    public AudioClip timerSound;
    public AudioClip celebrationSound;
    public AudioClip failSound;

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

    private void Start()
    {
        musicSource.clip = menuMusic;
        musicSource.Play();
    }

    private void Update()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            PlaySFX(clickSound);
        }
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            PlaySFX(clickSound);
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
}