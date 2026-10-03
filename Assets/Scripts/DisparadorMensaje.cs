using UnityEngine;

public class DisparadorMensaje : MonoBehaviour
{
    public enum ModoActivacion { AlIniciarEscena, AlEntrarZona, Manual }

    [Header("Cuándo se activa este mensaje")]
    public ModoActivacion modoActivacion = ModoActivacion.AlEntrarZona;

    [Header("Contenido")]
    [TextArea(2, 4)]
    public string[] mensajes;
    public bool[] sonSaltables;

    [Header("Opcional: bloquear movimiento mientras habla")]
    public MonoBehaviour scriptMovimientoJugador;

    [Header("Solo si el modo es 'Al Entrar Zona': activar solo una vez")]
    public bool soloUnaVez = true;
    private bool yaSeActivo = false;

    void Start()
    {
        if (modoActivacion == ModoActivacion.AlIniciarEscena)
        {
            Activar();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (modoActivacion != ModoActivacion.AlEntrarZona) return;
        if (soloUnaVez && yaSeActivo) return;

        if (collision.CompareTag("Player"))
        {
            Activar();
        }
    }

    // Método público: cualquier OTRO script (como el del guardia) puede llamar esto directamente
    public void Activar()
    {
        yaSeActivo = true;

        if (scriptMovimientoJugador != null) scriptMovimientoJugador.enabled = false;

        AdministradorCuadroInferior.Instancia.AbrirCuadroInferior(
            mensajes,
            sonSaltables,
            () => { if (scriptMovimientoJugador != null) scriptMovimientoJugador.enabled = true; }
        );
    }
}