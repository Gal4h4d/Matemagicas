using UnityEngine;
using TMPro;

public class Ecuacion : MonoBehaviour
{
    public TextMeshProUGUI textoOperacion;

    void Update()
    {
        textoOperacion.text = Generadorecuacion.Instance.ObtenerOperacion();
    }
}
