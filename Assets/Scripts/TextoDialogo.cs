using UnityEngine;
using TMPro;
using System.Collections;

public class TextoDialogo : MonoBehaviour
{
    public float Tiempos = 0.5f;
    public GameObject GloboTexto;
    public TextMeshProUGUI textoDialogo;

    private int vecesMostradoJefe = 0;
    private int vecesMostradoJugador = 0;

    public void ComentarioJefe(int Damage)
    {
        if (vecesMostradoJefe >= 3) return;

        GloboTexto.SetActive(true);

        if (Damage == 1)
        {
            textoDialogo.text = "Auch";
        }
        StartCoroutine(Aparecer(true)); 
        StartCoroutine(Shake(0.2f, 1f));
    }

    public void ComentarioJugador()
    {
        if (vecesMostradoJugador >= 2) return;

        GloboTexto.SetActive(true);
        textoDialogo.text = "¡Ups!.";

        StartCoroutine(Aparecer(false)); 
        StartCoroutine(Shake(0.2f, 0.5f));
    }

    IEnumerator Aparecer(bool esJefe)
    {
        if (esJefe) vecesMostradoJefe++;
        else vecesMostradoJugador++;

        yield return new WaitForSeconds(Tiempos);
        GloboTexto.SetActive(false);
    }

    IEnumerator Shake(float duration, float magnitude)
    {
        Vector3 originalPos = GloboTexto.transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            GloboTexto.transform.localPosition = originalPos + new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        GloboTexto.transform.localPosition = originalPos;
    }
}
