using UnityEngine;
using UnityEngine.InputSystem;

public class BasuraColectable : MonoBehaviour
{
    private bool jugadorCerca = false;

    void Update()
    {
        if (jugadorCerca && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Recoger();
        }
    }

    private void Recoger()
    {
        // Aquí luego conectamos el contador de basura del GDD
        Debug.Log("Basura recogida: " + gameObject.name);

        if (SistemaInteraccion.Instancia != null)
        {
            SistemaInteraccion.Instancia.OcultarIndicador(transform);
        }

        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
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
        }
    }
}