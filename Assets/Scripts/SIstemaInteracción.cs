using UnityEngine;

public class SistemaInteraccion : MonoBehaviour
{
    // Creamos una instancia global (Singletón) para llamarla fácilmente desde cualquier objeto
    public static SistemaInteraccion Instancia { get; private set; }

    [Header("Referencias de UI")]
    [Tooltip("Arrastra aquí el objeto del Indicador_Boton de la Jerarquía")]
    public GameObject indicadorBoton;
    public GameObject indicadorTijeras;

    [Tooltip("Separación vertical en píxeles por encima del objeto")]
    public float desfaseY = 100f;

    private Transform objetoActualTarget;
    private Camera camaraPrincipal;

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        camaraPrincipal = Camera.main;
        if (indicadorBoton != null) indicadorBoton.SetActive(false);
    }

    void Update()
    {
        // Si el cartel está encendido y hay un objeto objetivo asignado...
        if (indicadorBoton != null && indicadorBoton.activeSelf && objetoActualTarget != null)
        {
            // Posicionamos el Canvas directamente sobre las coordenadas del cofre
            Vector3 posicionMundo = objetoActualTarget.position;

            // El desfase Y ahora se mide en unidades del mundo (un valor entre 0.8f o 1.2f flotará perfecto)
            posicionMundo.y += (desfaseY / 10f);

            // Teletransportamos el Canvas al cofre en el espacio del juego
            indicadorBoton.transform.position = posicionMundo;
        }
    }


    // Función que llamará cualquier objeto (Cofre, cartel, etc.) al acercarse el jugador
    public void MostrarIndicador(Transform objetoTarget)
    {
        objetoActualTarget = objetoTarget;
        if (indicadorBoton != null) indicadorBoton.SetActive(true);
    }

    // Función que llamará el objeto cuando el jugador se aleje
    public void OcultarIndicador(Transform objetoTarget)
    {
        if (objetoActualTarget == objetoTarget)
        {
            objetoActualTarget = null;
            if (indicadorBoton != null) indicadorBoton.SetActive(false);
        }
    }
}
