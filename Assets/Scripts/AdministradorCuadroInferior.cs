using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System;
using System.Collections;

public class AdministradorCuadroInferior : MonoBehaviour
{
    public static AdministradorCuadroInferior Instancia { get; private set; }

    [Header("Referencias de UI")]
    public GameObject cajaDialogoInferior;
    public TextMeshProUGUI[] textosMensaje;
    public GameObject indicadorFlecha;

    [Header("Configuración")]
    public float velocidadTipeo = 0.03f;

    [HideInInspector]
    public bool cuadroAbierto = false;

    private string[] mensajesActuales;
    private bool[] saltablesActuales;
    private int paginaActual = 0;
    private bool escribiendoTexto = false;
    private Coroutine corrutinaTipeo;
    private Action alTerminarCallback;

    void Awake()
    {
        if (Instancia == null) Instancia = this;
        else { Destroy(gameObject); return; }

        if (cajaDialogoInferior != null) cajaDialogoInferior.SetActive(false);
    }

    void Start()
    {

    }

    void Update()
    {
        if (!cuadroAbierto) return;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (escribiendoTexto)
            {
                if (saltablesActuales[paginaActual])
                    CompletarTipeoInstantaneo();
            }
            else
            {
                if (saltablesActuales[paginaActual])
                    Avanzar();
            }
        }
    }

    /// <summary>
    /// Cualquier script puede llamar esto para mostrar mensajes en el cuadro inferior.
    /// mensajes y saltables deben tener el MISMO tamaño.
    /// alTerminar es opcional: código que se ejecuta cuando se cierra el cuadro (ej. reactivar movimiento).
    /// </summary>
    public void AbrirCuadroInferior(string[] mensajes, bool[] saltables, Action alTerminar = null)
    {
        mensajesActuales = mensajes;
        saltablesActuales = saltables;
        alTerminarCallback = alTerminar;
        paginaActual = 0;
        cuadroAbierto = true;

        cajaDialogoInferior.SetActive(true);
        MostrarPaginaActual();
    }

    private void MostrarPaginaActual()
    {
        if (indicadorFlecha != null) indicadorFlecha.SetActive(false);

        if (corrutinaTipeo != null) StopCoroutine(corrutinaTipeo);
        corrutinaTipeo = StartCoroutine(EscribirTexto(mensajesActuales[paginaActual]));
    }

    private IEnumerator EscribirTexto(string mensaje)
    {
        escribiendoTexto = true;
        foreach (TextMeshProUGUI texto in textosMensaje)
            if (texto != null) texto.text = "";

        foreach (char letra in mensaje)
        {
            foreach (TextMeshProUGUI texto in textosMensaje)
                if (texto != null) texto.text += letra;

            yield return new WaitForSeconds(velocidadTipeo);
        }

        escribiendoTexto = false;

        if (!saltablesActuales[paginaActual])
        {
            yield return new WaitForSeconds(1.5f);
            Avanzar();
        }
        else if (indicadorFlecha != null)
        {
            indicadorFlecha.SetActive(true);
        }
    }

    private void CompletarTipeoInstantaneo()
    {
        if (corrutinaTipeo != null) StopCoroutine(corrutinaTipeo);
        foreach (TextMeshProUGUI texto in textosMensaje)
            if (texto != null) texto.text = mensajesActuales[paginaActual];

        escribiendoTexto = false;
        if (indicadorFlecha != null) indicadorFlecha.SetActive(true);
    }

    private void Avanzar()
    {
        paginaActual++;
        if (paginaActual < mensajesActuales.Length)
        {
            MostrarPaginaActual();
        }
        else
        {
            CerrarCuadro();
        }
    }

    private void CerrarCuadro()
    {
        cuadroAbierto = false;
        cajaDialogoInferior.SetActive(false);
        if (indicadorFlecha != null) indicadorFlecha.SetActive(false);

        alTerminarCallback?.Invoke();
        alTerminarCallback = null;
    }
}