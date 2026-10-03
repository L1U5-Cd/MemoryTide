using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class AdministradorDialogo : MonoBehaviour
{
    public static AdministradorDialogo Instancia { get; private set; }

    [Header("Referencias de la Interfaz")]
    [Tooltip("Arrastra aquí el objeto Ventana_Pergamino (el contenedor principal)")]
    public GameObject objetoVentanaUI;

    [Tooltip("El componente Image del contenedor principal para cambiar el fondo")]
    public Image componenteFondoVentana;

    public TextMeshProUGUI textoMensaje;
    public Image imagenContenido;

    [HideInInspector]
    public bool ventanaAbierta = false;


    public GameObject fondoOscuro;

    void Awake()
    {
        // Nos registramos inmediatamente para que todos los scripts sepan que existimos
        if (Instancia == null)
        {
            Instancia = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        if (objetoVentanaUI != null)
            objetoVentanaUI.SetActive(false);

        if (fondoOscuro != null)
            fondoOscuro.SetActive(false); // agregar esta línea
    }


    // NUEVA FUNCIÓN DINÁMICA: Ahora recibe también el Sprite del fondo que debe usar
    public void AbrirVentanaInteractiva(string mensaje, Sprite fotoObjeto, Sprite diseñoFondo)
    {
        ventanaAbierta = true;
        objetoVentanaUI.SetActive(true);
        textoMensaje.text = mensaje;
        fondoOscuro.SetActive(true);

        // 1. Cambiamos el fondo de la ventana dinámicamente
        if (diseñoFondo != null && componenteFondoVentana != null)
        {
            componenteFondoVentana.sprite = diseñoFondo;
        }

        // 2. Mostramos u ocultamos la foto del tesoro/contenido
        if (fotoObjeto != null && imagenContenido != null)
        {
            imagenContenido.gameObject.SetActive(true);
            imagenContenido.sprite = fotoObjeto;
        }
        else if (imagenContenido != null)
        {
            imagenContenido.gameObject.SetActive(false);
        }
    }

    public void CerrarVentanaInteractiva()
    {
        ventanaAbierta = false;
        objetoVentanaUI.SetActive(false);
        fondoOscuro.SetActive(false);
    }

    void Update()
    {
        if (ventanaAbierta && EscPresionado())
        {
            CerrarVentanaInteractiva();
        }
    }

    private bool EscPresionado()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}