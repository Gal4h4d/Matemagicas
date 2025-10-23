using UnityEngine;

public class CrearOpciones : MonoBehaviour
{
    public Opcion1 opcion1;
    public Opcion2 opcion2;
    public Resultado resultado;

    public void ActualizarOpciones()
{
    Generadorecuacion.Instance.GenerarOperacion();

    opcion1.indice = 0;
    opcion2.indice = 1;
    resultado.indice = 2;

    opcion1.Actualizar();
    opcion2.Actualizar();
    resultado.Actualizar();
}

}
