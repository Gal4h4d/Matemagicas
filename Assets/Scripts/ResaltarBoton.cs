using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class ResaltarBoton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject BordeAnimado;
    public float velocidadParpadeo = 0.5f;

    private Coroutine parpadeo;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (parpadeo == null)
            parpadeo = StartCoroutine(ParpadearBorde());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (parpadeo != null)
        {
            StopCoroutine(parpadeo);
            parpadeo = null;
        }

        BordeAnimado.SetActive(false);
    }

    IEnumerator ParpadearBorde()
    {
        while (true)
        {
            BordeAnimado.SetActive(true);
            yield return new WaitForSeconds(velocidadParpadeo);
            BordeAnimado.SetActive(false);
            yield return new WaitForSeconds(velocidadParpadeo);
        }
    }
}
