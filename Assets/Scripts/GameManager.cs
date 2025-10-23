using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance { get; private set; }

 
    public AudioClip Boton;

  
    public int puntosTotalesGlobales { get { return puntosTotalesLocales; } }
    public int VidasGlobales { get { return Vidas; } }
  
   


    private int puntosTotalesLocales;

    private int Vidas = 3;

    private AudioSource audioSource;

    private float tiempoContador;
    private bool contarTiempo = true;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (Instance == null)
            Instance = this;
        else
            Debug.Log("Existe más de un manager");
    }

    void Start()
    {
        //tiempoContador = 10f;
    }

    void Update()
    {
        if (contarTiempo)
        {
            tiempoContador += Time.deltaTime;
        }
    
    }

    public Animator animacionIcono;
    public string Sonido = "IsMuted";

    private bool estaPausada = false;

    public void Boton_Sonido()
    {
        if (SFXManager.Instance == null || animacionIcono == null)
        {
            Debug.LogWarning("no agregaste algo");
            return;
        }

        if (estaPausada)
        {
            SFXManager.Instance.ReanudarMusica();
            animacionIcono.SetBool(Sonido, false);
            estaPausada = false;
        }
        else
        {
            SFXManager.Instance.DetenerMusica();
            animacionIcono.SetBool(Sonido, true);
            estaPausada = true;
        }
    }

  
    public void CambiarEscenarioMenu()
    {
        string escenaActual = SceneManager.GetActiveScene().name;
        if (audioSource != null && Boton != null && escenaActual == "Menu")
        {
            audioSource.PlayOneShot(Boton);
            Invoke("CargarNiveles", Boton.length);
        }
        else
        {
            CargarNiveles();
        }
    }

    public void Menu()
    {
        string escenaActual = SceneManager.GetActiveScene().name;
        if (audioSource != null && Boton != null && escenaActual == "Niveles")
        {
            audioSource.PlayOneShot(Boton);
            Invoke("CargarMenu", Boton.length);
        }
        else
        {
            CargarMenu();
        }
    }

    public void CambiarNivel1()
    {
        string escenaActual = SceneManager.GetActiveScene().name;
        if (audioSource != null && Boton != null && escenaActual == "Niveles")
        {
            audioSource.PlayOneShot(Boton);
            Invoke("CargarNivel1", Boton.length);
        }
        else
        {
            CargarNivel1();
        }
    }

    public void CambiarNivel2()
    {
        string escenaActual = SceneManager.GetActiveScene().name;
        if (audioSource != null && Boton != null && escenaActual == "Niveles")
        {
            audioSource.PlayOneShot(Boton);
            Invoke("CargarNivel2", Boton.length);
        }
        else
        {
            CargarNivel2();
        }
    }

    public void CambiarNivel3()
    {
        string escenaActual = SceneManager.GetActiveScene().name;
        if (audioSource != null && Boton != null && escenaActual == "Niveles")
        {
            audioSource.PlayOneShot(Boton);
            Invoke("CargarNivel3", Boton.length);
        }
        else
        {
            CargarNivel3();
        }
    }

    public void SiguienteNivel2()

    {   
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nivel 2");
    }

    public void SiguienteNivel3()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nivel 3");
    }


    void CargarNiveles()
    {   
        Time.timeScale = 1f;
        SceneManager.LoadScene("Niveles");
    }

    void CargarNivel1()
    {   
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nivel 1");
    }

    void CargarNivel2()
    {   
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nivel 2");
    }

    void CargarNivel3()
    {   
        Time.timeScale = 1f;
        SceneManager.LoadScene("Nivel 3");
    }

    void CargarMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }


    public void SumarPuntos(int puntosAsumar)
    {
        puntosTotalesLocales += puntosAsumar;
        Debug.Log("Puntos: " + puntosTotalesLocales);
    }

    public void Daño(int PuntosDaño)
    {
        Vidas -= PuntosDaño;
        Debug.Log("Vidas: " + Vidas);
    }
 

    public string TiempoFormateado()
    {
        int minutos = Mathf.FloorToInt(tiempoContador / 60);
        int segundos = Mathf.FloorToInt(tiempoContador % 60);
        return string.Format("{0:00}:{1:00}", minutos, segundos);
    }
}
