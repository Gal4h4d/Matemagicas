using System;
using UnityEngine;
using System.Collections;

public class Logicadejuego : MonoBehaviour
{
    public static Logicadejuego Instance { get; private set; }
    public GameObject Vida1;
    public GameObject Vida2;
    public GameObject Vida3;

    public Opcion2 opcion2;
    public Opcion1 opcion1;

    public TextoDialogo texto;

    private bool Fue_Golpeado = false;



    public CrearOpciones controladorOpciones;



    int ajefe = 1;


    private int Error = 1;
    private int RespuestasCorrectas;
    private int Numero;
    Boolean Ganaste = false;
    public DañoJefe dañoJefe;
    public int PuntosDañoJefe = 1;

    public int vidasJefe = 3;

    public bool GanasteGloblal { get { return Ganaste; } }
    public int vidasJefeGloblal { get { return vidasJefe; } }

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


    void Start()
    {
        controladorOpciones.ActualizarOpciones();
    }

public void VerificarRespuesta(int respuestaJugador)
{
    if (Fue_Golpeado) return;

    int respuestaCorrecta = Generadorecuacion.Instance.ObtenerResultado();

    if (respuestaJugador == respuestaCorrecta)
    {
        Fue_Golpeado = true;

        Instance.DamageBoss(PuntosDañoJefe);
        dañoJefe.Daño();
        texto.ComentarioJefe(ajefe);

        controladorOpciones.ActualizarOpciones();
        StartCoroutine(ReiniciarGolpe(1.5f));
    }
    else
    {
        if (Vida1.activeSelf || Vida2.activeSelf || Vida3.activeSelf)
        {
            GameManager.Instance.Daño(Error);
            texto.ComentarioJugador();
        }
    }
}



    public void DamageBoss(int PuntosDañoBoss)
    {
        vidasJefe -= PuntosDañoBoss;
        Debug.Log("VidasJefe: " + vidasJefe);
    }
        
        IEnumerator ReiniciarGolpe(float tiempo)
    {
        yield return new WaitForSeconds(tiempo);
        Fue_Golpeado = false;
    }

}
