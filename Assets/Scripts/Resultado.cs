using UnityEngine;
using TMPro;

public class Resultado : MonoBehaviour
{
    public TextMeshProUGUI textoResultado;
    public int indice;


    public void Actualizar()
    {
        int valor = Generadorecuacion.Instance.ObtenerRespuesta(indice);
        textoResultado.text = valor.ToString();
    }

    public int ObtenerNumero()
    {
        int numero;
        if (int.TryParse(textoResultado.text, out numero))
        {
            return numero;
        }
        else
        {
            Debug.LogWarning("No se convirtio");
            return -1;
        }
    }

    public void AlHacerClick()
{
    int valor = ObtenerNumero();
    Logicadejuego.Instance.VerificarRespuesta(valor);
}

}
