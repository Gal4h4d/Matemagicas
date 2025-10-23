using UnityEngine;
using System.Collections;
using System;

public class DañoJefe : MonoBehaviour
{
    public GameObject PantallaGanaste;
    public GameObject GloboDialogo;
    public GameObject Jefe;
    public float velocidadParpadeo = 0.5f;
    private Coroutine parpadeo;

    private AudioSource audioSource;
    public AudioClip DamageBoss;
    
    void Awake()
    {
      audioSource = GetComponent<AudioSource>();  
    }

    public void Daño()
    {
        int vidaActual = Logicadejuego.Instance.vidasJefeGloblal;

        if (vidaActual <= 2 && vidaActual >= 0 && parpadeo == null && audioSource != null && DamageBoss != null)
        {
            audioSource.PlayOneShot(DamageBoss);
            parpadeo = StartCoroutine(Parpadear());
        }
        if (vidaActual <= -1 )
        {   
            PantallaGanaste.SetActive(true);
            TiempoRecord.Instance.DetenerCronometro();
            Time.timeScale = 0f;
        }

    }



        IEnumerator Parpadear()
{
    for (int i = 0; i < 3; i++)
    {
        Jefe.SetActive(false);
        yield return new WaitForSeconds(velocidadParpadeo);
        Jefe.SetActive(true);
        yield return new WaitForSeconds(velocidadParpadeo);
    }
    parpadeo = null;
}


}
