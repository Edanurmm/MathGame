using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource bgMusic;
    public AudioSource sfx;

    public AudioClip greenAppleClip;
    public AudioClip redAppleClip;
    public AudioClip correctClip;
    public AudioClip wrongClip;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        bgMusic.loop = true;
        bgMusic.Play();
    }

    public void PlayGreenApple() { sfx.PlayOneShot(greenAppleClip); }
    public void PlayRedApple() { sfx.PlayOneShot(redAppleClip); }
    public void PlayCorrect() { sfx.PlayOneShot(correctClip); bgMusic.Stop(); }
    public void PlayWrong() { sfx.PlayOneShot(wrongClip); bgMusic.Stop(); }


    public AudioClip warningClip;  //uyarý sesi süre için 
    private bool warningPlayed = false;
    // Update içine ekle (PlayWrong'dan önce):
    public void PlayWarning()
    {
        sfx.PlayOneShot(warningClip);
    }
}