using UnityEngine;
using UnityEngine.SceneManagement;


public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }

    public AudioClip Title_Theme;
    public AudioClip Level_Theme;
    private AudioSource audioSource;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            audioSource = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        Scene escena = SceneManager.GetActiveScene();

        if (audioSource != null)
        {
            if (escena.name == "Menu" && audioSource.clip != Title_Theme && Title_Theme != null)
            {
                audioSource.Stop();
                audioSource.clip = Title_Theme;
                audioSource.loop = true;
                audioSource.Play();
            }

            if (escena.name == "Niveles" && audioSource.clip != Level_Theme && Level_Theme != null)
            {
                audioSource.Stop();
                audioSource.clip = Level_Theme;
                audioSource.loop = true;
                audioSource.Play();
            }
            if (escena.name == "Nivel 1" && audioSource.clip != Level_Theme && Level_Theme != null)
            {
                audioSource.Stop();
                audioSource.clip = Level_Theme;
                audioSource.loop = true;
                audioSource.Play();
            }
            if (escena.name == "Nivel 2" && audioSource.clip != Level_Theme && Level_Theme != null)
            {
                audioSource.Stop();
                audioSource.clip = Level_Theme;
                audioSource.loop = true;
                audioSource.Play();
            }
            if (escena.name == "Nivel 3" && audioSource.clip != Level_Theme && Level_Theme != null)
            {
                audioSource.Stop();
                audioSource.clip = Level_Theme;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
    }

    public void DetenerMusica()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
    public void ReanudarMusica()
{
    if (!audioSource.isPlaying && audioSource.clip != null)
        audioSource.Play();
}

}
