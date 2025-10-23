using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TiempoRecord : MonoBehaviour
{
    public static TiempoRecord Instance { get; private set; }


    public TextMeshProUGUI textoResultado;
    public float tiempoContador;
    public bool cronometroActivo = true;

    private string nombreNivel;

    void Start()
    {


        nombreNivel = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        tiempoContador = 0f;
        cronometroActivo = true;
    }

    void Update()
    {
        if (cronometroActivo)
        {
            tiempoContador += Time.deltaTime;
        }
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void DetenerCronometro()
    {
        cronometroActivo = false;

        float recordAnterior = PlayerPrefs.GetFloat("Record_" + nombreNivel, float.MaxValue);

        if (tiempoContador < recordAnterior)
        {
            // Nuevo récord
            PlayerPrefs.SetFloat("Record_" + nombreNivel, tiempoContador);
            textoResultado.text = $"¡Nuevo récord!\nTiempo: {GameManager.Instance.TiempoFormateado()}";
        }
        else
        {
            // No se superó el récord
            string recordFormateado = FormatearTiempo(recordAnterior);
            textoResultado.text = $"Tiempo: {GameManager.Instance.TiempoFormateado()}\n Récord: {recordFormateado}";
        }
    }

    private string FormatearTiempo(float tiempo)
    {
        int minutos = Mathf.FloorToInt(tiempo / 60);
        int segundos = Mathf.FloorToInt(tiempo % 60);
        return string.Format("{0:00}:{1:00}", minutos, segundos);
    }
    
    public void ReiniciarRecordActual()
{
    string nivel = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
    PlayerPrefs.DeleteAll();
    Debug.Log("Récord reiniciado para todos los niveles");
}

}
