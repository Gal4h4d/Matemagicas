using UnityEngine;
using TMPro;

public class Tiempo : MonoBehaviour
{
    public TextMeshProUGUI txt;

    void Update()
    {
        if (GameManager.Instance != null && txt != null)
        {
            txt.text = GameManager.Instance.TiempoFormateado();
        }
    }
}
