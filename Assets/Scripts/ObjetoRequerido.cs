using UnityEngine;
using UnityEngine.InputSystem;

public class ObjetoRequerido : MonoBehaviour
{
    [Tooltip("Debe coincidir EXACTAMENTE con el 'Item Requerido' que pongas en el animal correspondiente")]
    public string nombreItem;

    private bool jugadorCerca = false;

    void Update()
    {
        if (jugadorCerca && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            InventarioJuego.AgregarItem(nombreItem);

            if (SistemaInteraccion.Instancia != null)
                SistemaInteraccion.Instancia.OcultarIndicador(transform);

            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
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