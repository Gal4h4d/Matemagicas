using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class Generadorecuacion : MonoBehaviour
{
    public static Generadorecuacion Instance;

    private string operacionActual;
    private int resultadoCorrecto;
    private int[] respuestas = new int[3]; 

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void GenerarOperacion()
    {
        string escenaActual = SceneManager.GetActiveScene().name;

        if (escenaActual == "Nivel 1")
        {
            int numero1 = Random.Range(1, 11);
            int numero2 = Random.Range(1, 11);

            resultadoCorrecto = numero1 + numero2;
            operacionActual = $"{numero1} + {numero2} = ?";

            respuestas = new int[3];

            List<int> respuestasTemp = new List<int>();

            while (respuestasTemp.Count < 2)
            {
                int falsa = Random.Range(resultadoCorrecto - 5, resultadoCorrecto + 6);
                if (falsa != resultadoCorrecto && !respuestasTemp.Contains(falsa))
                {
                    respuestasTemp.Add(falsa);
                }
            }

            int indiceCorrecto = Random.Range(0, 3);
            respuestas[indiceCorrecto] = resultadoCorrecto;

            int j = 0;
            for (int i = 0; i < 3; i++)
            {
                if (i == indiceCorrecto) continue;
                respuestas[i] = respuestasTemp[j];
                j++;
            }
        }

        if (escenaActual == "Nivel 2")
        {
            int numero1 = Random.Range(1, 11);
            int numero2 = Random.Range(1, 11);

            resultadoCorrecto = numero1 - numero2;
            operacionActual = $"{numero1} - {numero2} = ?";

            respuestas = new int[3];

            List<int> respuestasTemp = new List<int>();

            while (respuestasTemp.Count < 2)
            {
                int falsa = Random.Range(resultadoCorrecto - 5, resultadoCorrecto + 6);
                if (falsa != resultadoCorrecto && !respuestasTemp.Contains(falsa))
                {
                    respuestasTemp.Add(falsa);
                }
            }

            int indiceCorrecto = Random.Range(0, 3);
            respuestas[indiceCorrecto] = resultadoCorrecto;

            int j = 0;
            for (int i = 0; i < 3; i++)
            {
                if (i == indiceCorrecto) continue;
                respuestas[i] = respuestasTemp[j];
                j++;
            }
        }
        
        if (escenaActual == "Nivel 3")
        {
            int numero1 = Random.Range(1, 11);
            int numero2 = Random.Range(1, 11);

            if (Random.value > 0.5f)
            {
                resultadoCorrecto = numero1 * numero2;
                operacionActual = $"{numero1} × {numero2} = ?";
            }
            else
            {
                resultadoCorrecto = numero1; 
                int producto = numero1 * numero2; 
                operacionActual = $"{producto} ÷ {numero2} = ?";
            }
            respuestas = new int[3];

            List<int> respuestasTemp = new List<int>();

            while (respuestasTemp.Count < 2)
            {
                int falsa = Random.Range(resultadoCorrecto - 5, resultadoCorrecto + 6);
                if (falsa != resultadoCorrecto && !respuestasTemp.Contains(falsa))
                {
                    respuestasTemp.Add(falsa);
                }
            }

            int indiceCorrecto = Random.Range(0, 3);
            respuestas[indiceCorrecto] = resultadoCorrecto;

            int j = 0;
            for (int i = 0; i < 3; i++)
            {
                if (i == indiceCorrecto) continue;
                respuestas[i] = respuestasTemp[j];
                j++;
            }
        }
        

    }


    public string ObtenerOperacion() => operacionActual;
    public int ObtenerResultado() => resultadoCorrecto;

    public int ObtenerRespuesta(int indice)
    {
        return respuestas[indice];
    }
}



