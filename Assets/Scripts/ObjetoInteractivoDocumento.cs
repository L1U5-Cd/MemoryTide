using UnityEngine;
using UnityEngine.InputSystem;

public class ObjetoInteractivoDocumento : MonoBehaviour
{
    [Header("Contenido del documento")]
    public Sprite diseñoFondo;
    public Sprite[] imagenes;
    [TextArea(2, 5)]
    public string[] textos;

    private bool jugadorCerca = false;

    void Update()
    {
        if (jugadorCerca && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (AdministradorPeriodico.Instancia == null || AdministradorPeriodico.Instancia.ventanaAbierta) return;

            AdministradorPeriodico.Instancia.AbrirVentana(diseñoFondo, imagenes, textos);

            if (SistemaInteraccion.Instancia != null)
                SistemaInteraccion.Instancia.OcultarIndicador(transform);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && (AdministradorPeriodico.Instancia == null || !AdministradorPeriodico.Instancia.ventanaAbierta))
        {
            jugadorCerca = true;
            if (SistemaInteraccion.Instancia != null) SistemaInteraccion.Instancia.MostrarIndicador(transform);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = false;
            if (SistemaInteraccion.Instancia != null) SistemaInteraccion.Instancia.OcultarIndicador(transform);
        }
    }
}