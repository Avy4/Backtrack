using UnityEngine;

public class PersistentAudio : MonoBehaviour
{
    [SerializeField] AudioClip portalClip;
    [SerializeField] AudioClip restartClip;
    [SerializeField] AudioClip[] playerDeathClips;
    public static PersistentAudio instance;
    private AudioSource audioSource;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(this.gameObject);
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayPortalClip()
    {
        audioSource.PlayOneShot(portalClip);
    }

    public void PlayRestartClip()
    {
        audioSource.PlayOneShot(restartClip);
    }

    public void PlayDeathClip()
    {
        // float randomValue = Random.Range(0f, 1f);

        // if (randomValue * 10 <= 9)
        // {   
        //     // Thanks for the clip Professor Stevens
        //     audioSource.PlayOneShot(playerDeathClips[0]);
        // }
        // else
        // {
        //     // Genuinely Terrifying (actually just too loud)
        //     audioSource.PlayOneShot(playerDeathClips[1]);
        // }

        audioSource.PlayOneShot(playerDeathClips[0]);
    }

    public bool IsPlaying()
    {
        return audioSource.isPlaying;
    }
}
