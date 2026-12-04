using UnityEngine;
using UnityEngine.InputSystem;

public class PuertaInteractiva : MonoBehaviour
{
    [Header("Destino")]
    public string escenaDestino;
    public string idPuntoSpawnDestino;

    [Header("Cómo se activa")]
    [Tooltip("Marcado: entra al tocar la puerta (como en Pokémon). Desmarcado: pide presionar E.")]
    public bool activarAlTocar = true;

    [Header("Opcional: congelar al jugador mientras dura el fundido")]
    public MonoBehaviour scriptMovimientoJugador;

    private bool jugadorCerca = false;
    private bool yaActivada = false;

    void Update()
    {
        if (activarAlTocar || yaActivada) return;

        if (jugadorCerca && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            Activar();
    }

    private void Activar()
    {
        if (yaActivada) return;

        if (GestorTransicionEscena.Instancia == null)
        {
            Debug.LogError("Falta el GestorTransicion en la escena. Agrega el prefab GestorTransicion.");
            return;
        }

        yaActivada = true;

        if (scriptMovimientoJugador != null) scriptMovimientoJugador.enabled = false;
        if (SistemaInteraccion.Instancia != null) SistemaInteraccion.Instancia.OcultarIndicador(transform);

        GestorTransicionEscena.Instancia.IrAEscena(escenaDestino, idPuntoSpawnDestino);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (activarAlTocar)
        {
            Activar();
            return;
        }

        jugadorCerca = true;
        if (SistemaInteraccion.Instancia != null) SistemaInteraccion.Instancia.MostrarIndicador(transform);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player") || activarAlTocar) return;

        jugadorCerca = false;
        if (SistemaInteraccion.Instancia != null) SistemaInteraccion.Instancia.OcultarIndicador(transform);
    }
}