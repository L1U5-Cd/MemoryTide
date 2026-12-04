using UnityEngine;
using UnityEngine.InputSystem;

public class ObjetoInteractivo : MonoBehaviour
{
    [Header("Visual de la Ventana")]
    [Tooltip("Arrastra aquí el diseño de fondo para ESTE objeto (Pergamino, Madera, Piedra, etc.)")]
    public Sprite diseñoFondoEspecifico;

    [Header("Contenido del Mensaje")]
    [TextArea(3, 5)]
    public string mensajeAlInteractuar = "Escribe aquí el texto que mostrará este objeto...";

    [Header("Visual del Contenido/Tesoro (Opcional)")]
    [Tooltip("Sprite del objeto interno (Llave, espada, medalla, etc.) o déjalo vacío si solo es texto")]
    public Sprite imagenContenidoInterno;

    [Header("Progreso (opcional, para condicionar otras cosas)")]
    [Tooltip("Si lo llenas, se registra en InventarioJuego al abrirse por primera vez")]
    public string idProgreso;

    private bool jugadorCerca = false;



    void Update()
    {
        if (jugadorCerca && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (AdministradorDialogo.Instancia != null && AdministradorDialogo.Instancia.ventanaAbierta)
            {
                AdministradorDialogo.Instancia.CerrarVentanaInteractiva();
                if (SistemaInteraccion.Instancia != null)
                {
                    SistemaInteraccion.Instancia.MostrarIndicador(transform);
                }
            }
            else
            {
                if (AdministradorDialogo.Instancia != null)
                {
                    AdministradorDialogo.Instancia.AbrirVentanaInteractiva(mensajeAlInteractuar, imagenContenidoInterno, diseñoFondoEspecifico);
                    if (!string.IsNullOrEmpty(idProgreso))
                    {
                        InventarioJuego.AgregarItem(idProgreso);
                    }
                }

                if (SistemaInteraccion.Instancia != null)
                {
                    SistemaInteraccion.Instancia.OcultarIndicador(transform);
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("¡ALGO TOCÓ EL COFRE!: " + collision.name);

        Debug.Log("AdministradorDialogo.Instancia es null? " + (AdministradorDialogo.Instancia == null));
        if (collision.CompareTag("Player") && AdministradorDialogo.Instancia != null && !AdministradorDialogo.Instancia.ventanaAbierta)
        {
            jugadorCerca = true;
            if (SistemaInteraccion.Instancia != null)
            {
                SistemaInteraccion.Instancia.MostrarIndicador(transform);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = false;
            if (SistemaInteraccion.Instancia != null)
            {
                SistemaInteraccion.Instancia.OcultarIndicador(transform);
            }
            if (AdministradorDialogo.Instancia != null)
            {
                AdministradorDialogo.Instancia.CerrarVentanaInteractiva();
            }
        }
    }
} // <── ESTA ES LA LLAVE QUE FALTA POR LA QUE UNITY RECLAMABA
