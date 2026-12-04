using UnityEngine;

public class PuntoSpawn : MonoBehaviour
{
    [Tooltip("Debe coincidir EXACTAMENTE con el 'Id Punto Spawn Destino' de la puerta que lleva aquí")]
    public string idPunto;

    void Start()
    {
        if (GestorTransicionEscena.proximoPuntoSpawn == idPunto)
        {
            GameObject jugador = GameObject.FindWithTag("Player");
            if (jugador != null)
            {
                jugador.transform.position = transform.position;
            }
        }
    }
}