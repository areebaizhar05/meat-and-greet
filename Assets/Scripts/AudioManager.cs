using UnityEngine;

//all the sounds are here. other scripts just call AudioManager.Instance.PlayCash() etc
//music gets faster near the end, tick tock loops in the last 30 sec,
//and the bg music goes quiet when the anomaly sound plays then comes back
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Music")]
    public AudioSource musicSource;          //Music child (loop + play on awake ticked)
    public float fastMusicSeconds = 15f;     //music speeds up when timer is below this
    public float fastMusicPitch = 1.25f;     //how fast, 1 = normal

    [Header("Clock ticking")]
    public AudioSource tickSource;           //Tick child (loop ticked, play on awake NOT ticked)
    public float tickSeconds = 30f;          //ticking starts at this (same time timer goes red)

    [Header("Sound effects")]
    public AudioSource sfxSource;            //SFX child (play on awake not ticked)
    public AudioClip cash;                   //coins added
    public AudioClip oof;                    //sanity lost
    public AudioClip squish;                 //anomaly killed


    [Header("Anomaly enters")]
    public AudioClip anomalyEnter;
    public float duckVolume = 0.1f;          //how quiet the music gets when anomaly sound plays
    public float fadeBackSeconds = 1.5f;     //how long music takes to go back to normal

    float musicVolume;   //normal music volume (whatever is set on the Music audio source)
    float duckTimer;     //music stays quiet while this is more than 0

    void Awake()
    {
        Instance = this;
        if (musicSource != null) musicVolume = musicSource.volume;
    }

    void OnDestroy() { if (Instance == this) Instance = null; }

    public void PlayCash() { Play(cash); }
    public void PlayOof() { Play(oof); }
    public void PlaySquish() { Play(squish); }

    //plays the anomaly sound and makes the music quiet for that long
    public void PlayAnomalyEnter()
    {
        if (anomalyEnter == null) return;
        Play(anomalyEnter);
        duckTimer = anomalyEnter.length;   //quiet for the whole length of the sound
    }

    void Play(AudioClip clip)
    {
        if (clip != null && sfxSource != null) sfxSource.PlayOneShot(clip);
    }

    void Update()
    {
        //music going quiet + coming back. uses unscaled time so it still works when shop is open (game is paused then)
        if (musicSource != null)
        {
            if (duckTimer > 0f)
            {
                duckTimer -= Time.unscaledDeltaTime;
                musicSource.volume = Mathf.MoveTowards(musicSource.volume, duckVolume, 4f * Time.unscaledDeltaTime);
            }
            else
            {
                float speed = fadeBackSeconds > 0f ? musicVolume / fadeBackSeconds : 100f;
                musicSource.volume = Mathf.MoveTowards(musicSource.volume, musicVolume, speed * Time.unscaledDeltaTime);
            }
        }

        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        //game over = stop music and ticking
        if (gm.IsOver)
        {
            if (musicSource != null && musicSource.isPlaying) musicSource.Stop();
            if (tickSource != null && tickSource.isPlaying) tickSource.Stop();
            return;
        }

        //speed up music in the last few seconds
        if (musicSource != null)
            musicSource.pitch = gm.TimeLeft <= fastMusicSeconds ? fastMusicPitch : 1f;

        //tick sound has 4 pairs of ticks so the audio would lowk loop till round gameover. pauses when shop is open bc timer is paused too
        if (tickSource != null && gm.TimeLeft <= tickSeconds)
        {
            if (gm.ShopOpen) tickSource.Pause();
            else if (!tickSource.isPlaying) tickSource.Play();
        }
    }
}
