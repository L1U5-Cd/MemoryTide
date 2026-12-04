using UnityEngine;

public class BarreraRequiereItem : MonoBehaviour
{
    [Header("Condición para dejar pasar")]
    [Tooltip("Debe coincidir con el id usado en InventarioJuego, ej: 'CofreAbierto'")]
    public string idRequerido;

    [Header("Mensaje si no cumple la condición")]
    [TextArea(2, 3)]
    public string mensajeBloqueo = "Primero debería revisar lo que hay en el cofre";

    [Header("Referencias")]
    [Tooltip("El GameObject hijo con el Collider2D SÓLIDO que bloquea físicamente (NO trigger)")]
    public Collider2D muroFisico;

    [Header("Config")]
    public float cooldownMensaje = 2f;
    private float ultimoMensaje = -999f;

    void Update()
    {
        bool cumplido = string.IsNullOrEmpty(idRequerido) || InventarioJuego.TieneItem(idRequerido);

        if (muroFisico != null)
            muroFisico.enabled = !cumplido;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        bool cumplido = string.IsNullOrEmpty(idRequerido) || InventarioJuego.TieneItem(idRequerido);
        if (cumplido) return;

        if (Time.time - ultimoMensaje < cooldownMensaje) return;
        ultimoMensaje = Time.time;

        if (AdministradorCuadroInferior.Instancia != null && !AdministradorCuadroInferior.Instancia.cuadroAbierto)
        {
            AdministradorCuadroInferior.Instancia.AbrirCuadroInferior(
                new string[] { mensajeBloqueo },
                new bool[] { true }
            );
        }
    }
}