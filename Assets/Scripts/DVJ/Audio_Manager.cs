using UnityEngine;

public class Audio_Manager : MonoBehaviour
{
    public static Audio_Manager instancia { get; private set; }

    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    //Ejemplos de posibles sonidos a reproducir
    public AudioClip menuMusic;
    public AudioClip gameMusic;
    public AudioClip creditsMusic;
    public AudioClip shopMusic;
    public AudioClip ambienceMusicBeach;
    public AudioClip buttonClick;
    public AudioClip sliderSound;
    public AudioClip correctAnswer;
    public AudioClip incorrectAnswer;
    public AudioClip timerSound;
    public AudioClip sensorSound; //Like someone fabricate something with metal (sounds of gears and screwing)
    public AudioClip initVisorSound; //bzzz-zip
    public AudioClip moveVisor; //Sintetitzed whoosh
    public AudioClip buySound; //To buy the objects from the shop
    public AudioClip doorSound; //To enter the shop and ship
    public AudioClip carSound; //Change Scene
    public AudioClip shipsAmbienceSound; //With some horns
    public AudioClip shipHornSound; //Just one horn
    public AudioClip shipMotorSound;
    public AudioClip metalLadder;
    public AudioClip celebrationSounds; //Mix with some claps and woohs
    public AudioClip failSound; //For example Ohhh and trumpet
    public AudioClip checkSound; //Like someone witing in a paper
    public AudioClip clickSound;
    public AudioClip fogSound; //Like wind?
    public AudioClip volcanoSound;
    public AudioClip electricCableConectedSound; //Zzszzssz
    public AudioClip combinationSound; //Like puff
    public AudioClip scanSound;
    public AudioClip lightSound; //Like ding!
    public AudioClip walkSound;
    //Later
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