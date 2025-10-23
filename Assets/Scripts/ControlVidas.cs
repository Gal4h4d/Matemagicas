using UnityEngine;

public class UI : MonoBehaviour
{
    private int Vidas;
    private int vidasPrevias;

    public GameObject Vida1;
    public GameObject Vida2;
    public GameObject Vida3;

    public GameObject PantallaPerder;
    private AudioSource audioSource;
    public AudioClip Daño;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        vidasPrevias = 3; 
    }

    void Update()
    {
        Vidas = GameManager.Instance.VidasGlobales;

        if (Vidas < vidasPrevias)
        {
            if (Vidas == 2)
            {
                Vida3.SetActive(false);
            }
            else if (Vidas == 1)
            {
                Vida2.SetActive(false);
            }
            else if (Vidas == 0)
            {
                Vida1.SetActive(false);
                PantallaPerder.SetActive(true);
                Time.timeScale = 0f;
            }

            if (audioSource != null && Daño != null)
            {
                audioSource.PlayOneShot(Daño);
            }

            vidasPrevias = Vidas; 
        }
    }
}
