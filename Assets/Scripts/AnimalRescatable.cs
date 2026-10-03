using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class AnimalRescatable : MonoBehaviour
{
    [Header("Ícono de interacción (GameObject hijo, ej: sprite de tijeras)")]
    public GameObject indicadorTijeras;

    [Header("Sprites de la secuencia")]
    public Sprite spriteAtrapado;
    public Sprite spriteLiberado;

    [Header("Tiempos (en segundos)")]
    public float tiempoParaLiberar = 2f;
    public float tiempoVisibleLiberado = 3f;

    [Header("Identificador único para guardar el progreso")]
    public string idGuardado;

    private bool jugadorCerca = false;
    private bool yaInteractuado = false;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    [Header("Objeto requerido para rescatar (dejar vacío si no necesita nada)")]
    public string itemRequerido;
    public string mensajeFaltaItem = "Necesito algo para ayudarlo...";

    void Awake()
    {
        PlayerPrefs.DeleteAll();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        if (PlayerPrefs.GetInt(idGuardado + "_Rescatado", 0) == 1)
        {
            Destroy(gameObject);
            return;
        }

        if (animator != null)
        {
            animator.enabled = true;
        }
        else if (spriteAtrapado != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = spriteAtrapado;
        }

        if (indicadorTijeras != null) indicadorTijeras.SetActive(false);
    }

    void Update()
    {
        if (yaInteractuado) return;

        if (jugadorCerca && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!string.IsNullOrEmpty(itemRequerido) && !InventarioJuego.TieneItem(itemRequerido))
            {
                if (AdministradorCuadroInferior.Instancia != null && !AdministradorCuadroInferior.Instancia.cuadroAbierto)
                {
                    AdministradorCuadroInferior.Instancia.AbrirCuadroInferior(
                        new string[] { mensajeFaltaItem },
                        new bool[] { true }
                    );
                }
                return; // no consume la interacción: el jugador puede volver a intentar después
            }

            yaInteractuado = true;
            if (indicadorTijeras != null) indicadorTijeras.SetActive(false);
            StartCoroutine(SecuenciaLiberacion());
        }
    }

    private IEnumerator SecuenciaLiberacion()
    {
        yield return new WaitForSeconds(tiempoParaLiberar);

        if (animator != null) animator.enabled = false;

        if (spriteLiberado != null && spriteRenderer != null)
            spriteRenderer.sprite = spriteLiberado;

        PlayerPrefs.SetInt(idGuardado + "_Rescatado", 1);

        yield return new WaitForSeconds(tiempoVisibleLiberado);

        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !yaInteractuado)
        {
            jugadorCerca = true;
            if (indicadorTijeras != null) indicadorTijeras.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = false;
            if (indicadorTijeras != null) indicadorTijeras.SetActive(false);
        }
    }
}